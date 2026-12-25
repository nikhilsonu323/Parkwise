using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;
using Parkwise.Api.DTOs;
using Parkwise.Api.Repositories.Interfaces;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class ReportsService(IParkingSessionRepository sessions) : IReportsService
{
    private static readonly TimeSpan IstOffset = TimeSpan.FromHours(5.5);

    public async Task<ParkingHistoryResponse> GetHistoryAsync(
        DateTimeOffset? from, DateTimeOffset? to, Guid? vehicleTypeId, string? search, CancellationToken ct = default)
    {
        var list = await sessions.GetHistoryAsync(from, to, vehicleTypeId, search, ct);

        var total = list.Sum(s => s.FinalAmount ?? 0m);
        var cash = list.Where(s => s.Payment?.Method == PaymentMethod.Cash).Sum(s => s.FinalAmount ?? 0m);
        var upi = list.Where(s => s.Payment?.Method == PaymentMethod.Upi).Sum(s => s.FinalAmount ?? 0m);

        return new ParkingHistoryResponse(total, list.Count, cash, upi, list.Select(ToDto).ToList());
    }

    public async Task<RevenueAnalyticsDto> GetAnalyticsAsync(
        DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct = default)
    {
        var nowIst = DateTimeOffset.UtcNow.ToOffset(IstOffset);
        var effectiveFrom = from ?? new DateTimeOffset(nowIst.Year, nowIst.Month, 1, 0, 0, 0, IstOffset).ToUniversalTime();
        var effectiveTo = to ?? DateTimeOffset.UtcNow;

        var list = await sessions.GetHistoryAsync(effectiveFrom, effectiveTo, null, null, ct);

        var total = list.Sum(s => s.FinalAmount ?? 0m);
        var cash = list.Where(s => s.Payment?.Method == PaymentMethod.Cash).Sum(s => s.FinalAmount ?? 0m);
        var upi = list.Where(s => s.Payment?.Method == PaymentMethod.Upi).Sum(s => s.FinalAmount ?? 0m);

        var cashPct = total > 0 ? Math.Round((double)(cash / total * 100m), 1) : 0;
        var upiPct = total > 0 ? Math.Round((double)(upi / total * 100m), 1) : 0;

        var trend = list
            .Where(s => s.ExitTime.HasValue)
            .GroupBy(s => s.ExitTime!.Value.ToOffset(IstOffset).Date)
            .OrderBy(g => g.Key)
            .Select(g => new DailyRevenuePointDto(
                g.Key.ToString("dd MMM"),
                g.Sum(s => s.FinalAmount ?? 0m),
                g.Where(s => s.Payment?.Method == PaymentMethod.Cash).Sum(s => s.FinalAmount ?? 0m),
                g.Where(s => s.Payment?.Method == PaymentMethod.Upi).Sum(s => s.FinalAmount ?? 0m),
                g.Count()))
            .ToList();

        return new RevenueAnalyticsDto(total, list.Count, cash, upi, cashPct, upiPct, trend);
    }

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
