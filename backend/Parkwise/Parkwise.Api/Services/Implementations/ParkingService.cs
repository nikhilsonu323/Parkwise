using System.Text.Json;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;
using Parkwise.Api.DTOs;
using Parkwise.Api.Repositories.Interfaces;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class ParkingService(
    IVehicleTypeRepository vehicleTypes,
    IRepository<Vehicle> vehicles,
    IParkingSessionRepository sessions,
    IBillingConfigurationRepository billingConfigs,
    IRepository<Payment> payments,
    IRepository<AuditLog> auditLogs,
    IUnitOfWork unitOfWork,
    IBillingCalculatorService billingCalculator,
    IRequestContext requestContext) : IParkingService
{
    public async Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(bool activeOnly, CancellationToken ct = default)
    {
        var list = await vehicleTypes.GetOrderedAsync(activeOnly, ct);
        return list.Select(vt => new VehicleTypeDto(vt.Id, vt.Name, vt.IconKey, vt.SortOrder, vt.IsActive)).ToList();
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken ct = default)
    {
        // Business day in IST (+05:30)
        var istOffset = TimeSpan.FromHours(5.5);
        var nowIst = DateTimeOffset.UtcNow.ToOffset(istOffset);
        var startOfDayUtc = new DateTimeOffset(nowIst.Date, istOffset).ToUniversalTime();

        var active = await sessions.GetActiveSessionsAsync(null, null, ct);
        var enteredToday = await sessions.GetEnteredSinceAsync(startOfDayUtc, ct);
        var completedToday = await sessions.GetCompletedSinceAsync(startOfDayUtc, ct);
        var recent = await sessions.GetRecentActivityAsync(5, ct);

        var todayCollection = completedToday.Sum(s => s.FinalAmount ?? 0m);

        return new DashboardSummaryDto(
            todayCollection,
            active.Count,
            enteredToday.Count,
            completedToday.Count,
            recent.Select(ToDto).ToList());
    }

    public async Task<(bool Success, bool IsConflict, string? Error, ParkingSessionDto? Data)> RegisterEntryAsync(
        CreateVehicleEntryRequest request, CancellationToken ct = default)
    {
        var employeeId = requestContext.UserId;
        var regNo = NormalizeRegistration(request.RegistrationNumber);
        if (string.IsNullOrWhiteSpace(regNo) || regNo.Length < 4)
            return (false, false, "Please enter a valid vehicle registration number.", null);

        var vehicleType = await vehicleTypes.GetByIdAsync(request.VehicleTypeId, ct);
        if (vehicleType is null || !vehicleType.IsActive)
            return (false, false, "Selected vehicle type is invalid or inactive.", null);

        var existingActive = await sessions.GetActiveByVehicleNumberAsync(regNo, ct);
        if (existingActive is not null)
        {
            return (
                false,
                true,
                $"{regNo} already has an active parking session ({existingActive.ReceiptNumber}).",
                ToDto(existingActive));
        }

        var now = DateTimeOffset.UtcNow;
        var vehicle = await vehicles.FirstOrDefaultAsync(v => v.RegistrationNumber == regNo, ct);
        if (vehicle is null)
        {
            vehicle = new Vehicle
            {
                Id = Guid.NewGuid(),
                RegistrationNumber = regNo,
                VehicleTypeId = vehicleType.Id,
                CreatedBy = employeeId,
                CreatedAt = now
            };
            await vehicles.AddAsync(vehicle, ct);
        }
        else if (vehicle.VehicleTypeId != vehicleType.Id)
        {
            vehicle.VehicleTypeId = vehicleType.Id;
            vehicle.ModifiedBy = employeeId;
            vehicles.Update(vehicle);
        }

        var receiptNumber = await sessions.GenerateNextReceiptNumberAsync(now.Year, ct);
        var session = new ParkingSession
        {
            Id = Guid.NewGuid(),
            ReceiptNumber = receiptNumber,
            VehicleId = vehicle.Id,
            VehicleTypeId = vehicleType.Id,
            EntryTime = now,
            Status = ParkingSessionStatus.Active,
            EnteredBy = employeeId,
            Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim(),
            CreatedBy = employeeId,
            CreatedAt = now
        };

        await sessions.AddAsync(session, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var created = await sessions.GetByIdWithDetailsAsync(session.Id, ct);
        return (true, false, null, ToDto(created!));
    }

    public async Task<IReadOnlyList<ParkingSessionDto>> GetActiveSessionsAsync(
        string? search, Guid? vehicleTypeId, CancellationToken ct = default)
    {
        var list = await sessions.GetActiveSessionsAsync(search, vehicleTypeId, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ExitLookupResponse?> LookupForExitAsync(string query, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(query)) return null;

        var trimmed = query.Trim();
        ParkingSession? session;

        if (trimmed.StartsWith("PK-", StringComparison.OrdinalIgnoreCase))
        {
            session = await sessions.GetByReceiptNumberAsync(trimmed, ct);
            if (session is not null && session.Status != ParkingSessionStatus.Active)
                session = null;
        }
        else
        {
            session = await sessions.GetActiveByVehicleNumberAsync(NormalizeRegistration(trimmed), ct);
            session ??= await sessions.GetByReceiptNumberAsync(trimmed, ct);
            if (session is not null && session.Status != ParkingSessionStatus.Active)
                session = null;
        }

        if (session is null) return null;

        var config = await billingConfigs.GetEffectiveConfigAsync(session.VehicleTypeId, ct);
        if (config is null)
            throw new InvalidOperationException("No active billing configuration found.");

        var preview = billingCalculator.Calculate(session.EntryTime, DateTimeOffset.UtcNow, config);
        return new ExitLookupResponse(ToDto(session), preview);
    }

    public async Task<(bool Success, bool IsConflict, string? Error, ParkingSessionDto? Data)> CompleteExitAsync(
        Guid sessionId, CompleteExitRequest request, CancellationToken ct = default)
    {
        var employeeId = requestContext.UserId;
        var canOverride = requestContext.HasPrivilege(PrivilegeKeys.BillingOverride);
        var session = await sessions.GetByIdWithDetailsAsync(sessionId, ct);
        if (session is null)
            return (false, false, "Parking session not found.", null);

        if (session.Status != ParkingSessionStatus.Active)
            return (false, true, $"Session {session.ReceiptNumber} is already {session.Status}.", ToDto(session));

        var config = await billingConfigs.GetEffectiveConfigAsync(session.VehicleTypeId, ct);
        if (config is null)
            return (false, false, "No active billing configuration found.", null);

        var exitTime = DateTimeOffset.UtcNow;
        var preview = billingCalculator.Calculate(session.EntryTime, exitTime, config);

        var finalAmount = preview.CalculatedAmount;
        var isOverridden = false;

        if (request.OverrideAmount.HasValue && request.OverrideAmount.Value != preview.CalculatedAmount)
        {
            if (!canOverride)
                return (false, false, "You do not have the billing.override privilege.", null);

            if (request.OverrideAmount.Value < 0)
                return (false, false, "Override amount cannot be negative.", null);

            if (string.IsNullOrWhiteSpace(request.OverrideReason))
                return (false, false, "A reason is required when overriding the parking amount.", null);

            finalAmount = request.OverrideAmount.Value;
            isOverridden = true;
        }

        session.ExitTime = exitTime;
        session.Status = ParkingSessionStatus.Completed;
        session.ExitedBy = employeeId;
        session.CalculatedDurationMinutes = preview.ActualDurationMinutes;
        session.BillableDurationMinutes = preview.BillableDurationMinutes;
        session.BillingConfigVersion = preview.BillingConfigVersion;
        session.CalculatedAmount = preview.CalculatedAmount;
        session.FinalAmount = finalAmount;
        session.IsOverridden = isOverridden;
        session.OverrideReason = isOverridden ? request.OverrideReason!.Trim() : null;
        session.OverriddenBy = isOverridden ? employeeId : null;
        session.ModifiedBy = employeeId;

        sessions.Update(session);

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            ParkingSessionId = session.Id,
            Method = request.PaymentMethod,
            Amount = finalAmount,
            Status = PaymentStatus.Completed,
            CollectedBy = employeeId,
            PaidAt = exitTime,
            CreatedAt = exitTime
        };
        await payments.AddAsync(payment, ct);

        if (isOverridden)
        {
            await auditLogs.AddAsync(new AuditLog
            {
                Id = Guid.NewGuid(),
                EntityName = nameof(ParkingSession),
                EntityId = session.Id,
                Action = "BillingOverride",
                OldValuesJson = JsonSerializer.Serialize(new { preview.CalculatedAmount, preview.BillableDurationMinutes }),
                NewValuesJson = JsonSerializer.Serialize(new { FinalAmount = finalAmount }),
                Reason = session.OverrideReason,
                PerformedBy = employeeId,
                CreatedAt = exitTime
            }, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);

        var updated = await sessions.GetByIdWithDetailsAsync(session.Id, ct);
        return (true, false, null, ToDto(updated!));
    }

    public async Task<ParkingSessionDto?> GetReceiptAsync(Guid sessionId, CancellationToken ct = default)
    {
        var session = await sessions.GetByIdWithDetailsAsync(sessionId, ct);
        return session is null ? null : ToDto(session);
    }

    private static string NormalizeRegistration(string input)
        => string.Join(" ", input.Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    private static ParkingSessionDto ToDto(ParkingSession s) => new(
        s.Id,
        s.ReceiptNumber,
        s.Vehicle.RegistrationNumber,
        s.VehicleTypeId,
        s.VehicleType.Name,
        s.VehicleType.IconKey,
        s.EntryTime,
        s.ExitTime,
        s.Status,
        s.EntryEmployee?.FullName ?? "Staff",
        s.ExitEmployee?.FullName,
        s.CalculatedDurationMinutes,
        s.BillableDurationMinutes,
        s.CalculatedAmount,
        s.FinalAmount,
        s.IsOverridden,
        s.OverrideReason,
        s.Payment?.Method,
        s.Payment?.PaidAt,
        s.Remarks);
}
