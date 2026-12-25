using Parkwise.Api.DTOs;

namespace Parkwise.Api.Services.Interfaces;

public interface IReportsService
{
    Task<ParkingHistoryResponse> GetHistoryAsync(
        DateTimeOffset? from, DateTimeOffset? to, Guid? vehicleTypeId, string? search, CancellationToken ct = default);

    Task<RevenueAnalyticsDto> GetAnalyticsAsync(
        DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct = default);
}
