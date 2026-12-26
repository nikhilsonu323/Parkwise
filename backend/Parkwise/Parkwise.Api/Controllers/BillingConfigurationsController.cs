using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.Authorization;
using Parkwise.Api.Data;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/billing")]
[Authorize]
public class BillingConfigurationsController(IAdminService adminService) : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(PrivilegeKeys.BillingManage)]
    public async Task<ActionResult<IReadOnlyList<BillingConfigDto>>> GetActive(CancellationToken ct)
        => Ok(await adminService.GetActiveBillingConfigsAsync(ct));

    [HttpPost]
    [RequirePrivilege(PrivilegeKeys.BillingManage)]
    public async Task<ActionResult<BillingConfigDto>> Save([FromBody] UpsertBillingConfigRequest request, CancellationToken ct)
    {
        var (success, error, data) = await adminService.SaveBillingConfigAsync(request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }
}
