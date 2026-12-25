using Parkwise.Api.Domain.Entities;
using Parkwise.Api.DTOs;

namespace Parkwise.Api.Services.Interfaces;

public interface IBillingCalculatorService
{
    ExitCalculationPreviewDto Calculate(DateTimeOffset entryTime, DateTimeOffset exitTime, BillingConfiguration config);
}

public interface IParkingService
{
    Task<IReadOnlyList<VehicleTypeDto>> GetVehicleTypesAsync(bool activeOnly, CancellationToken ct = default);
    Task<DashboardSummaryDto> GetDashboardSummaryAsync(CancellationToken ct = default);
    Task<(bool Success, bool IsConflict, string? Error, ParkingSessionDto? Data)> RegisterEntryAsync(
        Guid employeeId, CreateVehicleEntryRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSessionDto>> GetActiveSessionsAsync(string? search, Guid? vehicleTypeId, CancellationToken ct = default);
    Task<ExitLookupResponse?> LookupForExitAsync(string query, CancellationToken ct = default);
    Task<(bool Success, bool IsConflict, string? Error, ParkingSessionDto? Data)> CompleteExitAsync(
        Guid sessionId, Guid employeeId, bool canOverride, CompleteExitRequest request, CancellationToken ct = default);
    Task<ParkingSessionDto?> GetReceiptAsync(Guid sessionId, CancellationToken ct = default);
}
