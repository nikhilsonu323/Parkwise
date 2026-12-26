using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Parkwise.Api.Authorization;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.DTOs;
using Parkwise.Api.Repositories.Interfaces;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class AdminService(
    IVehicleTypeRepository vehicleTypes,
    IBillingConfigurationRepository billingConfigs,
    IRoleRepository roles,
    IEmployeeRepository employees,
    IRepository<AuditLog> auditLogs,
    IUnitOfWork unitOfWork,
    IRequestContext requestContext) : IAdminService
{
    private readonly PasswordHasher<Employee> _hasher = new();

    public async Task<(bool Success, string? Error, VehicleTypeDto? Data)> CreateVehicleTypeAsync(
        UpsertVehicleTypeRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Vehicle type name is required.", null);

        var exists = await vehicleTypes.AnyAsync(vt => vt.Name.ToLower() == name.ToLower(), ct);
        if (exists)
            return (false, $"Vehicle type '{name}' already exists.", null);

        var entity = new VehicleType
        {
            Id = Guid.NewGuid(),
            Name = name,
            IconKey = string.IsNullOrWhiteSpace(request.IconKey) ? "directions_car" : request.IconKey.Trim(),
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
            CreatedBy = actorId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await vehicleTypes.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, new VehicleTypeDto(entity.Id, entity.Name, entity.IconKey, entity.SortOrder, entity.IsActive));
    }

    public async Task<(bool Success, string? Error, VehicleTypeDto? Data)> UpdateVehicleTypeAsync(
        Guid id, UpsertVehicleTypeRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var entity = await vehicleTypes.GetByIdAsync(id, ct);
        if (entity is null)
            return (false, "Vehicle type not found.", null);

        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Vehicle type name is required.", null);

        var duplicate = await vehicleTypes.AnyAsync(vt => vt.Id != id && vt.Name.ToLower() == name.ToLower(), ct);
        if (duplicate)
            return (false, $"Vehicle type '{name}' already exists.", null);

        entity.Name = name;
        entity.IconKey = string.IsNullOrWhiteSpace(request.IconKey) ? "directions_car" : request.IconKey.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsActive = request.IsActive;
        entity.ModifiedBy = actorId;

        vehicleTypes.Update(entity);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, new VehicleTypeDto(entity.Id, entity.Name, entity.IconKey, entity.SortOrder, entity.IsActive));
    }

    public async Task<IReadOnlyList<BillingConfigDto>> GetActiveBillingConfigsAsync(CancellationToken ct = default)
    {
        var list = await billingConfigs.GetActiveConfigurationsAsync(ct);
        return list.Select(b => new BillingConfigDto(
            b.Id,
            b.VehicleTypeId,
            b.VehicleType?.Name,
            b.RateAmount,
            b.IntervalMinutes,
            b.DurationRoundingMode,
            b.RoundDurationToMinutes,
            b.AmountRoundingMode,
            b.RoundAmountTo,
            b.GraceMinutes,
            b.Version,
            b.IsActive,
            b.CreatedAt)).ToList();
    }

    public async Task<(bool Success, string? Error, BillingConfigDto? Data)> SaveBillingConfigAsync(
        UpsertBillingConfigRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        if (request.RateAmount < 0)
            return (false, "Rate amount cannot be negative.", null);
        if (request.IntervalMinutes <= 0 || request.RoundDurationToMinutes <= 0 || request.RoundAmountTo <= 0)
            return (false, "Interval and rounding steps must be greater than zero.", null);

        string? vehicleTypeName = null;
        if (request.VehicleTypeId.HasValue)
        {
            var vt = await vehicleTypes.GetByIdAsync(request.VehicleTypeId.Value, ct);
            if (vt is null) return (false, "Selected vehicle type not found.", null);
            vehicleTypeName = vt.Name;
        }

        // Deactivate previous active config for this scope (Global or VehicleTypeId)
        var currentActive = await billingConfigs.FindAsync(
            b => b.VehicleTypeId == request.VehicleTypeId && b.IsActive, ct);

        foreach (var old in currentActive)
        {
            old.IsActive = false;
            old.ModifiedBy = actorId;
            billingConfigs.Update(old);
        }

        var nextVersion = await billingConfigs.GetNextVersionAsync(request.VehicleTypeId, ct);
        var now = DateTimeOffset.UtcNow;

        var newConfig = new BillingConfiguration
        {
            Id = Guid.NewGuid(),
            VehicleTypeId = request.VehicleTypeId,
            RateAmount = request.RateAmount,
            IntervalMinutes = request.IntervalMinutes,
            DurationRoundingMode = request.DurationRoundingMode,
            RoundDurationToMinutes = request.RoundDurationToMinutes,
            AmountRoundingMode = request.AmountRoundingMode,
            RoundAmountTo = request.RoundAmountTo,
            GraceMinutes = Math.Max(0, request.GraceMinutes),
            Version = nextVersion,
            IsActive = true,
            CreatedBy = actorId,
            CreatedAt = now
        };

        await billingConfigs.AddAsync(newConfig, ct);

        await auditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = nameof(BillingConfiguration),
            EntityId = newConfig.Id,
            Action = "BillingConfigUpdated",
            NewValuesJson = JsonSerializer.Serialize(new
            {
                newConfig.VehicleTypeId,
                newConfig.RateAmount,
                newConfig.IntervalMinutes,
                newConfig.DurationRoundingMode,
                newConfig.RoundDurationToMinutes,
                newConfig.AmountRoundingMode,
                newConfig.RoundAmountTo,
                newConfig.GraceMinutes,
                newConfig.Version
            }),
            PerformedBy = actorId,
            CreatedAt = now
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, new BillingConfigDto(
            newConfig.Id,
            newConfig.VehicleTypeId,
            vehicleTypeName,
            newConfig.RateAmount,
            newConfig.IntervalMinutes,
            newConfig.DurationRoundingMode,
            newConfig.RoundDurationToMinutes,
            newConfig.AmountRoundingMode,
            newConfig.RoundAmountTo,
            newConfig.GraceMinutes,
            newConfig.Version,
            newConfig.IsActive,
            newConfig.CreatedAt));
    }

    public async Task<IReadOnlyList<PrivilegeDto>> GetAllPrivilegesAsync(CancellationToken ct = default)
    {
        var list = await roles.GetAllPrivilegesAsync(ct);
        return list.Select(p => new PrivilegeDto(p.Id, p.Key, p.Module, p.Description)).ToList();
    }

    public async Task<IReadOnlyList<RoleDto>> GetAllRolesAsync(CancellationToken ct = default)
    {
        var list = await roles.GetAllWithPrivilegesAsync(ct);
        return list.Select(ToRoleDto).ToList();
    }

    public async Task<(bool Success, string? Error, RoleDto? Data)> CreateRoleAsync(
        UpsertRoleRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Role name is required.", null);

        if (await roles.AnyAsync(r => r.Name.ToLower() == name.ToLower(), ct))
            return (false, $"Role '{name}' already exists.", null);

        var allPrivs = await roles.GetAllPrivilegesAsync(ct);
        var selectedKeys = request.PrivilegeKeys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var matchedPrivs = allPrivs.Where(p => selectedKeys.Contains(p.Key)).ToList();

        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsSystemRole = false,
            IsActive = request.IsActive,
            CreatedBy = actorId,
            CreatedAt = DateTimeOffset.UtcNow
        };

        foreach (var priv in matchedPrivs)
        {
            role.RolePrivileges.Add(new RolePrivilege { RoleId = role.Id, PrivilegeId = priv.Id, Privilege = priv });
        }

        await roles.AddAsync(role, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, ToRoleDto(role));
    }

    public async Task<(bool Success, string? Error, RoleDto? Data)> UpdateRoleAsync(
        Guid id, UpsertRoleRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var role = await roles.GetByIdWithPrivilegesAsync(id, ct);
        if (role is null)
            return (false, "Role not found.", null);

        var name = request.Name.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Role name is required.", null);

        if (await roles.AnyAsync(r => r.Id != id && r.Name.ToLower() == name.ToLower(), ct))
            return (false, $"Role '{name}' already exists.", null);

        var allPrivs = await roles.GetAllPrivilegesAsync(ct);
        var selectedKeys = request.PrivilegeKeys.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var matchedPrivs = allPrivs.Where(p => selectedKeys.Contains(p.Key)).ToList();

        role.Name = name;
        role.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        role.IsActive = request.IsActive;
        role.ModifiedBy = actorId;

        role.RolePrivileges.Clear();
        foreach (var priv in matchedPrivs)
        {
            role.RolePrivileges.Add(new RolePrivilege { RoleId = role.Id, PrivilegeId = priv.Id, Privilege = priv });
        }

        roles.Update(role);
        await unitOfWork.SaveChangesAsync(ct);

        return (true, null, ToRoleDto(role));
    }

    public async Task<IReadOnlyList<EmployeeListItemDto>> GetAllEmployeesAsync(CancellationToken ct = default)
    {
        var list = await employees.GetAllWithRolesAsync(ct);
        return list.Select(ToEmployeeDto).ToList();
    }

    public async Task<EmployeeListItemDto?> GetEmployeeByIdAsync(Guid id, CancellationToken ct = default)
    {
        var emp = await employees.GetByIdWithRolesAsync(id, ct);
        return emp is null ? null : ToEmployeeDto(emp);
    }

    public async Task<(bool Success, string? Error, CreateEmployeeResponse? Data)> CreateEmployeeAsync(
        CreateEmployeeRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Phone))
            return (false, "Full name and phone number are required.", null);

        var phone = request.Phone.Trim();
        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();

        if (await employees.AnyAsync(e => e.Phone == phone, ct))
            return (false, "An employee with this phone number already exists.", null);

        if (email is not null && await employees.AnyAsync(e => e.Email != null && e.Email.ToLower() == email, ct))
            return (false, "An employee with this email already exists.", null);

        var code = await employees.GenerateNextEmployeeCodeAsync(ct);
        var tempPassword = GenerateTemporaryPassword();
        var now = DateTimeOffset.UtcNow;

        var emp = new Employee
        {
            Id = Guid.NewGuid(),
            EmployeeCode = code,
            FullName = request.FullName.Trim(),
            Phone = phone,
            Email = email,
            MustChangePassword = false, // For now setting default must change password to false
            IsActive = true,
            CreatedBy = actorId,
            CreatedAt = now
        };
        emp.PasswordHash = _hasher.HashPassword(emp, tempPassword);

        foreach (var roleId in request.RoleIds.Distinct())
        {
            emp.EmployeeRoles.Add(new EmployeeRole { EmployeeId = emp.Id, RoleId = roleId });
        }

        await employees.AddAsync(emp, ct);
        await auditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = nameof(Employee),
            EntityId = emp.Id,
            Action = "EmployeeCreated",
            NewValuesJson = JsonSerializer.Serialize(new { emp.EmployeeCode, emp.FullName, emp.Phone, emp.Email, request.RoleIds }),
            PerformedBy = actorId,
            CreatedAt = now
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);

        var created = await employees.GetByIdWithRolesAsync(emp.Id, ct);
        return (true, null, new CreateEmployeeResponse(ToEmployeeDto(created!), tempPassword));
    }

    public async Task<(bool Success, string? Error, EmployeeListItemDto? Data)> UpdateEmployeeAsync(
        Guid id, UpdateEmployeeRequest request, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var emp = await employees.GetByIdWithRolesAsync(id, ct);
        if (emp is null)
            return (false, "Employee not found.", null);

        if (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Phone))
            return (false, "Full name and phone number are required.", null);

        var phone = request.Phone.Trim();
        var email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim().ToLowerInvariant();

        if (await employees.AnyAsync(e => e.Id != id && e.Phone == phone, ct))
            return (false, "Another employee already uses this phone number.", null);

        if (email is not null && await employees.AnyAsync(e => e.Id != id && e.Email != null && e.Email.ToLower() == email, ct))
            return (false, "Another employee already uses this email.", null);

        emp.FullName = request.FullName.Trim();
        emp.Phone = phone;
        emp.Email = email;
        emp.IsActive = request.IsActive;
        emp.ModifiedBy = actorId;

        emp.EmployeeRoles.Clear();
        foreach (var roleId in request.RoleIds.Distinct())
        {
            emp.EmployeeRoles.Add(new EmployeeRole { EmployeeId = emp.Id, RoleId = roleId });
        }

        employees.Update(emp);
        await auditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = nameof(Employee),
            EntityId = emp.Id,
            Action = "EmployeeUpdated",
            NewValuesJson = JsonSerializer.Serialize(new { emp.FullName, emp.Phone, emp.Email, emp.IsActive, request.RoleIds }),
            PerformedBy = actorId,
            CreatedAt = DateTimeOffset.UtcNow
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);

        var updated = await employees.GetByIdWithRolesAsync(emp.Id, ct);
        return (true, null, ToEmployeeDto(updated!));
    }

    public async Task<(bool Success, string? Error, AdminResetPasswordResponse? Data)> ResetEmployeePasswordAsync(
        Guid id, CancellationToken ct = default)
    {
        var actorId = requestContext.UserId;
        var emp = await employees.GetByIdAsync(id, ct);
        if (emp is null)
            return (false, "Employee not found.", null);

        var tempPassword = GenerateTemporaryPassword();
        emp.PasswordHash = _hasher.HashPassword(emp, tempPassword);
        emp.MustChangePassword = true;
        emp.ModifiedBy = actorId;
        employees.Update(emp);

        await auditLogs.AddAsync(new AuditLog
        {
            Id = Guid.NewGuid(),
            EntityName = nameof(Employee),
            EntityId = emp.Id,
            Action = "AdminPasswordReset",
            PerformedBy = actorId,
            CreatedAt = DateTimeOffset.UtcNow
        }, ct);

        await unitOfWork.SaveChangesAsync(ct);
        return (true, null, new AdminResetPasswordResponse(emp.EmployeeCode, tempPassword));
    }

    private static string GenerateTemporaryPassword()
        => $"Pk@{RandomNumberGenerator.GetInt32(100000, 999999)}";

    private static RoleDto ToRoleDto(Role r) => new(
        r.Id,
        r.Name,
        r.Description,
        r.IsSystemRole,
        r.IsActive,
        r.RolePrivileges.Select(rp => rp.Privilege.Key).OrderBy(k => k).ToList());

    private static EmployeeListItemDto ToEmployeeDto(Employee e) => new(
        e.Id,
        e.EmployeeCode,
        e.FullName,
        e.Phone,
        e.Email,
        e.MustChangePassword,
        e.IsActive,
        e.LastLoginAt,
        e.EmployeeRoles.Select(er => new RoleRefDto(er.RoleId, er.Role.Name)).OrderBy(r => r.Name).ToList());
}
