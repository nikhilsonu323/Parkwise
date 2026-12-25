using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/vehicle-types")]
[Authorize]
public class VehicleTypesController(IParkingService parkingService, IAdminService adminService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VehicleTypeDto>>> GetAll([FromQuery] bool activeOnly = true, CancellationToken ct = default)
        => Ok(await parkingService.GetVehicleTypesAsync(activeOnly, ct));

    [HttpPost]
    [RequirePrivilege(PrivilegeKeys.VehicleTypesManage)]
    public async Task<ActionResult<VehicleTypeDto>> Create([FromBody] UpsertVehicleTypeRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.CreateVehicleTypeAsync(actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPut("{id:guid}")]
    [RequirePrivilege(PrivilegeKeys.VehicleTypesManage)]
    public async Task<ActionResult<VehicleTypeDto>> Update(Guid id, [FromBody] UpsertVehicleTypeRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.UpdateVehicleTypeAsync(id, actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    private Guid? GetCurrentEmployeeId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
