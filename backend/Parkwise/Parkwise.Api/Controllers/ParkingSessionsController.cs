using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/parking")]
[Authorize]
public class ParkingSessionsController(IParkingService parkingService) : ControllerBase
{
    [HttpGet("dashboard")]
    [RequirePrivilege(PrivilegeKeys.DashboardView)]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard(CancellationToken ct)
        => Ok(await parkingService.GetDashboardSummaryAsync(ct));

    [HttpPost("entry")]
    [RequirePrivilege(PrivilegeKeys.EntryCreate)]
    public async Task<ActionResult<ParkingSessionDto>> RegisterEntry([FromBody] CreateVehicleEntryRequest request, CancellationToken ct)
    {
        var employeeId = GetCurrentEmployeeId();
        if (employeeId is null) return Unauthorized();

        var (success, isConflict, error, data) = await parkingService.RegisterEntryAsync(employeeId.Value, request, ct);
        if (!success)
        {
            if (isConflict) return Conflict(new { message = error, activeSession = data });
            return BadRequest(new { message = error });
        }

        return Ok(data);
    }

    [HttpGet("active")]
    [RequirePrivilege(PrivilegeKeys.ParkedView)]
    public async Task<ActionResult<IReadOnlyList<ParkingSessionDto>>> GetActive(
        [FromQuery] string? search,
        [FromQuery] Guid? vehicleTypeId,
        CancellationToken ct)
        => Ok(await parkingService.GetActiveSessionsAsync(search, vehicleTypeId, ct));

    [HttpGet("exit/lookup")]
    [RequirePrivilege(PrivilegeKeys.ExitProcess)]
    public async Task<ActionResult<ExitLookupResponse>> LookupForExit([FromQuery] string query, CancellationToken ct)
    {
        var result = await parkingService.LookupForExitAsync(query, ct);
        if (result is null) return NotFound(new { message = "No active parking session found for that vehicle or receipt number." });
        return Ok(result);
    }

    [HttpPost("{id:guid}/exit")]
    [RequirePrivilege(PrivilegeKeys.ExitProcess)]
    public async Task<ActionResult<ParkingSessionDto>> CompleteExit(
        Guid id,
        [FromBody] CompleteExitRequest request,
        CancellationToken ct)
    {
        var employeeId = GetCurrentEmployeeId();
        if (employeeId is null) return Unauthorized();

        var canOverride = User.HasClaim("privilege", PrivilegeKeys.BillingOverride);
        var (success, isConflict, error, data) = await parkingService.CompleteExitAsync(id, employeeId.Value, canOverride, request, ct);
        if (!success)
        {
            if (isConflict) return Conflict(new { message = error, session = data });
            return BadRequest(new { message = error });
        }

        return Ok(data);
    }

    [HttpGet("{id:guid}/receipt")]
    public async Task<ActionResult<ParkingSessionDto>> GetReceipt(Guid id, CancellationToken ct)
    {
        var receipt = await parkingService.GetReceiptAsync(id, ct);
        if (receipt is null) return NotFound(new { message = "Receipt not found." });
        return Ok(receipt);
    }

    private Guid? GetCurrentEmployeeId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
