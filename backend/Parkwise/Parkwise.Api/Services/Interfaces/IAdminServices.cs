using Parkwise.Api.DTOs;

namespace Parkwise.Api.Services.Interfaces;

public interface IAdminService
{
    // Vehicle Types
    Task<(bool Success, string? Error, VehicleTypeDto? Data)> CreateVehicleTypeAsync(UpsertVehicleTypeRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error, VehicleTypeDto? Data)> UpdateVehicleTypeAsync(Guid id, UpsertVehicleTypeRequest request, CancellationToken ct = default);

    // Billing Configurations
    Task<IReadOnlyList<BillingConfigDto>> GetActiveBillingConfigsAsync(CancellationToken ct = default);
    Task<(bool Success, string? Error, BillingConfigDto? Data)> SaveBillingConfigAsync(UpsertBillingConfigRequest request, CancellationToken ct = default);

    // Roles & Privileges
    Task<IReadOnlyList<PrivilegeDto>> GetAllPrivilegesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RoleDto>> GetAllRolesAsync(CancellationToken ct = default);
    Task<(bool Success, string? Error, RoleDto? Data)> CreateRoleAsync(UpsertRoleRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error, RoleDto? Data)> UpdateRoleAsync(Guid id, UpsertRoleRequest request, CancellationToken ct = default);

    // Employees
    Task<IReadOnlyList<EmployeeListItemDto>> GetAllEmployeesAsync(CancellationToken ct = default);
    Task<EmployeeListItemDto?> GetEmployeeByIdAsync(Guid id, CancellationToken ct = default);
    Task<(bool Success, string? Error, CreateEmployeeResponse? Data)> CreateEmployeeAsync(CreateEmployeeRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error, EmployeeListItemDto? Data)> UpdateEmployeeAsync(Guid id, UpdateEmployeeRequest request, CancellationToken ct = default);
    Task<(bool Success, string? Error, AdminResetPasswordResponse? Data)> ResetEmployeePasswordAsync(Guid id, CancellationToken ct = default);
}
