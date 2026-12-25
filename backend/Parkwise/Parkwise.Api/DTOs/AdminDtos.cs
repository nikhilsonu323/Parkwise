using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.DTOs;

public record UpsertVehicleTypeRequest(
    string Name,
    string IconKey,
    int SortOrder,
    bool IsActive);

public record BillingConfigDto(
    Guid Id,
    Guid? VehicleTypeId,
    string? VehicleTypeName,
    decimal RateAmount,
    int IntervalMinutes,
    RoundingMode DurationRoundingMode,
    int RoundDurationToMinutes,
    RoundingMode AmountRoundingMode,
    int RoundAmountTo,
    int GraceMinutes,
    int Version,
    bool IsActive,
    DateTimeOffset CreatedAt);

public record UpsertBillingConfigRequest(
    Guid? VehicleTypeId,
    decimal RateAmount,
    int IntervalMinutes,
    RoundingMode DurationRoundingMode,
    int RoundDurationToMinutes,
    RoundingMode AmountRoundingMode,
    int RoundAmountTo,
    int GraceMinutes);

public record PrivilegeDto(
    Guid Id,
    string Key,
    string Module,
    string Description);

public record RoleRefDto(Guid Id, string Name);

public record RoleDto(
    Guid Id,
    string Name,
    string? Description,
    bool IsSystemRole,
    bool IsActive,
    IReadOnlyList<string> PrivilegeKeys);

public record UpsertRoleRequest(
    string Name,
    string? Description,
    bool IsActive,
    IReadOnlyList<string> PrivilegeKeys);

public record EmployeeListItemDto(
    Guid Id,
    string EmployeeCode,
    string FullName,
    string Phone,
    string? Email,
    bool MustChangePassword,
    bool IsActive,
    DateTimeOffset? LastLoginAt,
    IReadOnlyList<RoleRefDto> Roles);

public record CreateEmployeeRequest(
    string FullName,
    string Phone,
    string? Email,
    IReadOnlyList<Guid> RoleIds);

public record CreateEmployeeResponse(
    EmployeeListItemDto Employee,
    string TemporaryPassword);

public record UpdateEmployeeRequest(
    string FullName,
    string Phone,
    string? Email,
    bool IsActive,
    IReadOnlyList<Guid> RoleIds);

public record AdminResetPasswordResponse(
    string EmployeeCode,
    string TemporaryPassword);
