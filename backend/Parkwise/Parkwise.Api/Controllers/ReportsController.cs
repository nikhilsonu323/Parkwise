using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController(IReportsService reportsService) : ControllerBase
{
    [HttpGet("history")]
    [RequirePrivilege(PrivilegeKeys.HistoryView)]
    public async Task<ActionResult<ParkingHistoryResponse>> GetHistory(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        [FromQuery] Guid? vehicleTypeId,
        [FromQuery] string? search,
        CancellationToken ct)
        => Ok(await reportsService.GetHistoryAsync(from, to, vehicleTypeId, search, ct));

    [HttpGet("analytics")]
    [RequirePrivilege(PrivilegeKeys.AnalyticsView)]
    public async Task<ActionResult<RevenueAnalyticsDto>> GetAnalytics(
        [FromQuery] DateTimeOffset? from,
        [FromQuery] DateTimeOffset? to,
        CancellationToken ct)
        => Ok(await reportsService.GetAnalyticsAsync(from, to, ct));
}
