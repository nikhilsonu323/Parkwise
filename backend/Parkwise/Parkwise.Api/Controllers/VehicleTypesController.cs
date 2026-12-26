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
        var (success, error, data) = await adminService.CreateVehicleTypeAsync(request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPut("{id:guid}")]
    [RequirePrivilege(PrivilegeKeys.VehicleTypesManage)]
    public async Task<ActionResult<VehicleTypeDto>> Update(Guid id, [FromBody] UpsertVehicleTypeRequest request, CancellationToken ct)
    {
        var (success, error, data) = await adminService.UpdateVehicleTypeAsync(id, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }
}
