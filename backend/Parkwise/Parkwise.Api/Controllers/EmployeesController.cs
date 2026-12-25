using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/employees")]
[Authorize]
public class EmployeesController(IAdminService adminService) : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(PrivilegeKeys.EmployeesManage)]
    public async Task<ActionResult<IReadOnlyList<EmployeeListItemDto>>> GetAll(CancellationToken ct)
        => Ok(await adminService.GetAllEmployeesAsync(ct));

    [HttpGet("{id:guid}")]
    [RequirePrivilege(PrivilegeKeys.EmployeesManage)]
    public async Task<ActionResult<EmployeeListItemDto>> GetById(Guid id, CancellationToken ct)
    {
        var item = await adminService.GetEmployeeByIdAsync(id, ct);
        return item is null ? NotFound(new { message = "Employee not found." }) : Ok(item);
    }

    [HttpPost]
    [RequirePrivilege(PrivilegeKeys.EmployeesManage)]
    public async Task<ActionResult<CreateEmployeeResponse>> Create([FromBody] CreateEmployeeRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.CreateEmployeeAsync(actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPut("{id:guid}")]
    [RequirePrivilege(PrivilegeKeys.EmployeesManage)]
    public async Task<ActionResult<EmployeeListItemDto>> Update(Guid id, [FromBody] UpdateEmployeeRequest request, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.UpdateEmployeeAsync(id, actorId.Value, request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPost("{id:guid}/reset-password")]
    [RequirePrivilege(PrivilegeKeys.EmployeesManage)]
    public async Task<ActionResult<AdminResetPasswordResponse>> ResetPassword(Guid id, CancellationToken ct)
    {
        var actorId = GetCurrentEmployeeId();
        if (actorId is null) return Unauthorized();

        var (success, error, data) = await adminService.ResetEmployeePasswordAsync(id, actorId.Value, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    private Guid? GetCurrentEmployeeId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) ? id : null;
    }
}
