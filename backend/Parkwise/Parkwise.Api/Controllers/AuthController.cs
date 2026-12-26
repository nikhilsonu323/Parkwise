using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var (success, error, data) = await authService.LoginAsync(request, ct);
        if (!success) return Unauthorized(new { message = error });
        return Ok(data);
    }

    [HttpPost("set-password")]
    [Authorize]
    public async Task<ActionResult<LoginResponse>> SetPassword([FromBody] SetPasswordRequest request, CancellationToken ct)
    {
        var (success, error, data) = await authService.SetPasswordAsync(request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(data);
    }

    [HttpPost("forgot-password/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestForgotPasswordOtp([FromBody] ForgotPasswordOtpRequest request, CancellationToken ct)
    {
        var (success, message) = await authService.RequestEmailOtpAsync(request, ct);
        if (!success) return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message });
        return Ok(new { message });
    }

    [HttpPost("reset-password/otp")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPasswordWithOtp([FromBody] ResetPasswordWithOtpRequest request, CancellationToken ct)
    {
        var (success, error) = await authService.ResetPasswordWithOtpAsync(request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(new { message = "Password updated successfully. You can now sign in." });
    }

    [HttpPost("reset-password/passkey")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPasswordWithPassKey([FromBody] ResetPasswordWithPassKeyRequest request, CancellationToken ct)
    {
        var (success, error) = await authService.ResetPasswordWithPassKeyAsync(request, ct);
        if (!success) return BadRequest(new { message = error });
        return Ok(new { message = "Password updated successfully. You can now sign in." });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<EmployeeProfileDto>> Me(CancellationToken ct)
    {
        var profile = await authService.GetProfileAsync(ct);
        if (profile is null) return Unauthorized();
        return Ok(profile);
    }
}
