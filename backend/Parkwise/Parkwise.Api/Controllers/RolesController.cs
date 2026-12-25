using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize]
public class RolesController(IAdminService adminService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<RoleDto>>> GetAll(CancellationToken ct)
        => Ok(await adminService.GetAllRolesAsync(ct));

    [HttpGet("privileges")]
    [RequirePrivilege(PrivilegeKeys.RolesManage)]
    public async Task<ActionResult<IReadOnlyList<PrivilegeDto>>> GetPrivileges(CancellationToken ct)
        => Ok(await adminService.GetAllPrivilegesAsync(ct));

    [HttpPost]
    [RequirePrivilege(PrivilegeKeys.RolesManage)]
    public async Task<ActionResult<RoleDto>> Create([FromBody] UpsertRoleRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.CreateRoleAsync(actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPut("{id:guid}")]
    [RequirePrivilege(PrivilegeKeys.RolesManage)]
    public async Task<ActionResult<RoleDto>> Update(Guid id, [FromBody] UpsertRoleRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.UpdateRoleAsync(id, actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    private Guid? GetCurrentEmployeeId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
