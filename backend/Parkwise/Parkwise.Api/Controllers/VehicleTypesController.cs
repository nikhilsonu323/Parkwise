using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/vehicle-types")]
[Authorize]
public class VehicleTypesController(IParkingService parkingService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VehicleTypeDto>>> GetAll([FromQuery] bool activeOnly = true, CancellationToken ct = default)
        => Ok(await parkingService.GetVehicleTypesAsync(activeOnly, ct));
}
