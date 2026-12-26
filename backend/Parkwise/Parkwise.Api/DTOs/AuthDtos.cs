namespace Parkwise.Api.DTOs;

public record LoginRequest(string Identifier, string Password);

public record EmployeeProfileDto(
    Guid Id,
    string EmployeeCode,
    string FullName,
    string Phone,
    string? Email,
    bool MustChangePassword,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Privileges);

public record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    EmployeeProfileDto User);

public record SetPasswordRequest(string? CurrentPassword, string NewPassword);

public record ForgotPasswordOtpRequest(string Email);

public record ResetPasswordWithOtpRequest(string Email, string Otp, string NewPassword);

public record ResetPasswordWithPassKeyRequest(string Identifier, string PassKey, string NewPassword);
