using Parkwise.Api.Domain.Entities;
using Parkwise.Api.DTOs;

namespace Parkwise.Api.Services.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAt) GenerateToken(Employee employee, IReadOnlyList<string> roles, IReadOnlyList<string> privileges);
}

public interface IEmailService
{
    Task<bool> SendPasswordResetOtpAsync(string toEmail, string fullName, string otp, CancellationToken ct = default);
}

public interface IAuthService
{
    Task<(bool Success, string? Error, LoginResponse? Data)> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error, LoginResponse? Data)> SetPasswordAsync(SetPasswordRequest request, CancellationToken ct = default);
    Task<(bool Success, string Message)> RequestEmailOtpAsync(ForgotPasswordOtpRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error)> ResetPasswordWithOtpAsync(ResetPasswordWithOtpRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error)> ResetPasswordWithPassKeyAsync(ResetPasswordWithPassKeyRequest request, CancellationToken ct = default);
    Task<EmployeeProfileDto?> GetProfileAsync(CancellationToken ct = default);
}
