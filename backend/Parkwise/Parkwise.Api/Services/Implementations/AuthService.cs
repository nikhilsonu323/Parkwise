using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Parkwise.Api.Authorization;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;
using Parkwise.Api.DTOs;
using Parkwise.Api.Options;
using Parkwise.Api.Repositories.Interfaces;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class AuthService(
    IEmployeeRepository employees,
    IRepository<PasswordResetToken> resetTokens,
    IRepository<AuditLog> auditLogs,
    IUnitOfWork unitOfWork,
    IJwtTokenService jwtService,
    IEmailService emailService,
    IOptions<AuthOptions> authOptions,
    IRequestContext requestContext) : IAuthService
{
    private readonly PasswordHasher<Employee> _hasher = new();

    public async Task<(bool Success, string? Error, LoginResponse? Data)> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.Password))
            return (false, "Employee ID/email/phone and password are required.", null);

        var employee = await employees.GetByIdentifierWithRolesAsync(request.Identifier, ct);
        if (employee is null || !employee.IsActive)
            return (false, "Invalid credentials or inactive account.", null);

        var verify = _hasher.VerifyHashedPassword(employee, employee.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
            return (false, "Invalid credentials or inactive account.", null);

        employee.LastLoginAt = DateTimeOffset.UtcNow;
        employees.Update(employee);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, BuildLoginResponse(employee));
    }

    public async Task<(bool Success, string? Error, LoginResponse? Data)> SetPasswordAsync(
        SetPasswordRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.NewPassword) || request.NewPassword.Length < 8)
            return (false, "New password must be at least 8 characters.", null);

        var employee = await employees.GetByIdWithRolesAsync(requestContext.UserId, ct);
        if (employee is null || !employee.IsActive)
            return (false, "Employee account not found or inactive.", null);

        if (!employee.MustChangePassword)
        {
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
                return (false, "Current password is required.", null);

            var verify = _hasher.VerifyHashedPassword(employee, employee.PasswordHash, request.CurrentPassword);
            if (verify == PasswordVerificationResult.Failed)
                return (false, "Current password is incorrect.", null);
        }

        employee.PasswordHash = _hasher.HashPassword(employee, request.NewPassword);
        employee.MustChangePassword = false;
        employee.ModifiedBy = employee.Id;
        employees.Update(employee);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, BuildLoginResponse(employee));
    }

    public async Task<(bool Success, string Message)> RequestEmailOtpAsync(ForgotPasswordOtpRequest request, CancellationToken ct = default)
    {
        const string genericMsg = "If an active account matches that email, an OTP has been sent.";
        if (string.IsNullOrWhiteSpace(request.Email))
            return (true, genericMsg);

        var employee = await employees.GetByIdentifierWithRolesAsync(request.Email.Trim(), ct);
        if (employee is null || !employee.IsActive || string.IsNullOrWhiteSpace(employee.Email))
            return (true, genericMsg);

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        var token = new PasswordResetToken
        {
            Id = Guid.NewGuid(),
            EmployeeId = employee.Id,
            CodeHash = HashOtp(otp),
            Channel = ResetTokenChannel.EmailOtp,
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(15),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await resetTokens.AddAsync(token, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var sent = await emailService.SendPasswordResetOtpAsync(employee.Email, employee.FullName, otp, ct);
        if (!sent)
            return (false, "Email service is not configured yet. Please ask your Admin to reset your password.");

        return (true, genericMsg);
    }

    public async Task<(bool Success, string? Error)> ResetPasswordWithOtpAsync(ResetPasswordWithOtpRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Otp) || string.IsNullOrWhiteSpace(request.NewPassword))
            return (false, "Email, OTP, and new password are required.");

        if (request.NewPassword.Length < 8)
            return (false, "New password must be at least 8 characters.");

        var employee = await employees.GetByIdentifierWithRolesAsync(request.Email.Trim(), ct);
        if (employee is null || !employee.IsActive)
            return (false, "Invalid or expired OTP.");

        var now = DateTimeOffset.UtcNow;
        var otpHash = HashOtp(request.Otp.Trim());
        var activeTokens = await resetTokens.FindAsync(t =>
            t.EmployeeId == employee.Id &&
            t.Channel == ResetTokenChannel.EmailOtp &&
            t.UsedAt == null &&
            t.ExpiresAt > now, ct);

        var matching = activeTokens.OrderByDescending(t => t.CreatedAt).FirstOrDefault(t => t.CodeHash == otpHash);
        if (matching is null)
            return (false, "Invalid or expired OTP.");

        matching.UsedAt = now;
        resetTokens.Update(matching);

        employee.PasswordHash = _hasher.HashPassword(employee, request.NewPassword);
        employee.MustChangePassword = false;
        employee.ModifiedBy = employee.Id;
        employees.Update(employee);

        await unitOfWork.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> ResetPasswordWithPassKeyAsync(
        ResetPasswordWithPassKeyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Identifier) || string.IsNullOrWhiteSpace(request.PassKey) || string.IsNullOrWhiteSpace(request.NewPassword))
            return (false, "Employee ID/email/phone, pass key, and new password are required.");

        if (request.NewPassword.Length < 8)
            return (false, "New password must be at least 8 characters.");

        var configuredKey = authOptions.Value.PasswordResetPassKey;
        if (string.IsNullOrWhiteSpace(configuredKey))
            return (false, "Password reset pass key is not configured on the server.");

        var providedBytes = Encoding.UTF8.GetBytes(request.PassKey.Trim());
        var expectedBytes = Encoding.UTF8.GetBytes(configuredKey);
        if (providedBytes.Length != expectedBytes.Length ||
            !CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes))
        {
            return (false, "Invalid pass key.");
        }

        var employee = await employees.GetByIdentifierWithRolesAsync(request.Identifier, ct);
        if (employee is null || !employee.IsActive)
            return (false, "Active employee account not found.");

        employee.PasswordHash = _hasher.HashPassword(employee, request.NewPassword);
        employee.MustChangePassword = false;
        employee.ModifiedBy = employee.Id;
        employees.Update(employee);

        await auditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = nameof(Employee),
            EntityId = employee.Id,
            Action = "PassKeyPasswordReset",
            PerformedBy = employee.Id,
            CreatedAt = DateTimeOffset.UtcNow
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<EmployeeProfileDto?> GetProfileAsync(CancellationToken ct = default)
    {
        var employee = await employees.GetByIdWithRolesAsync(requestContext.UserId, ct);
        if (employee is null || !employee.IsActive) return null;
        return BuildProfile(employee);
    }

    private LoginResponse BuildLoginResponse(Employee employee)
    {
        var profile = BuildProfile(employee);
        var (token, expiresAt) = jwtService.GenerateToken(employee, profile.Roles, profile.Privileges);
        return new LoginResponse(token, expiresAt, profile);
    }

    private static EmployeeProfileDto BuildProfile(Employee employee)
    {
        var activeRoles = employee.EmployeeRoles
            .Select(er => er.Role)
            .Where(r => r.IsActive)
            .ToList();

        var roleNames = activeRoles.Select(r => r.Name).Distinct().OrderBy(n => n).ToList();
        var privileges = activeRoles
            .SelectMany(r => r.RolePrivileges)
            .Select(rp => rp.Privilege.Key)
            .Distinct()
            .OrderBy(k => k)
            .ToList();

        return new EmployeeProfileDto(
            employee.Id,
            employee.EmployeeCode,
            employee.FullName,
            employee.Phone,
            employee.Email,
            employee.MustChangePassword,
            roleNames,
            privileges);
    }

    private static string HashOtp(string otp)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
        return Convert.ToHexString(bytes);
    }
}
