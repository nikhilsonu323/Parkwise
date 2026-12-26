using Microsoft.EntityFrameworkCore;
using Parkwise.Api.Data;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;
using Parkwise.Api.Repositories.Interfaces;

namespace Parkwise.Api.Repositories.Implementations;

public class EmployeeRepository(ParkwiseDbContext db) : Repository<Employee>(db), IEmployeeRepository
{
    public async Task<Employee?> GetByIdentifierWithRolesAsync(string identifier, CancellationToken ct = default)
    {
        var normalized = identifier.Trim().ToLowerInvariant();
        return await Db.Employees
            .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
                    .ThenInclude(r => r.RolePrivileges)
                        .ThenInclude(rp => rp.Privilege)
            .FirstOrDefaultAsync(e =>
                e.EmployeeCode.ToLower() == normalized ||
                e.Phone == identifier.Trim() ||
                (e.Email != null && e.Email.ToLower() == normalized), ct);
    }

    public async Task<Employee?> GetByIdWithRolesAsync(Guid id, CancellationToken ct = default)
        => await Db.Employees
            .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
                    .ThenInclude(r => r.RolePrivileges)
                        .ThenInclude(rp => rp.Privilege)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

    public async Task<IReadOnlyList<Employee>> GetAllWithRolesAsync(CancellationToken ct = default)
        => await Db.Employees
            .AsNoTracking()
            .Include(e => e.EmployeeRoles)
                .ThenInclude(er => er.Role)
            .OrderBy(e => e.EmployeeCode)
            .ToListAsync(ct);

    public async Task<string> GenerateNextEmployeeCodeAsync(CancellationToken ct = default)
    {
        var count = await Db.Employees.CountAsync(ct);
        return $"EMP-{count + 1:D3}";
    }
}

public class RoleRepository(ParkwiseDbContext db) : Repository<Role>(db), IRoleRepository
{
    public async Task<Role?> GetByIdWithPrivilegesAsync(Guid id, CancellationToken ct = default)
        => await Db.Roles
            .Include(r => r.RolePrivileges)
                .ThenInclude(rp => rp.Privilege)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

    public async Task<IReadOnlyList<Role>> GetAllWithPrivilegesAsync(CancellationToken ct = default)
        => await Db.Roles
            .AsNoTracking()
            .Include(r => r.RolePrivileges)
                .ThenInclude(rp => rp.Privilege)
            .OrderBy(r => r.Name)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Privilege>> GetAllPrivilegesAsync(CancellationToken ct = default)
        => await Db.Privileges
            .AsNoTracking()
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Key)
            .ToListAsync(ct);
}

public class VehicleTypeRepository(ParkwiseDbContext db) : Repository<VehicleType>(db), IVehicleTypeRepository
{
    public async Task<IReadOnlyList<VehicleType>> GetOrderedAsync(bool activeOnly, CancellationToken ct = default)
    {
        var query = Db.VehicleTypes.AsNoTracking();
        if (activeOnly) query = query.Where(vt => vt.IsActive);
        return await query.OrderBy(vt => vt.SortOrder).ThenBy(vt => vt.Name).ToListAsync(ct);
    }
}

public class ParkingSessionRepository(ParkwiseDbContext db) : Repository<ParkingSession>(db), IParkingSessionRepository
{
    public async Task<ParkingSession?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await Db.ParkingSessions
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.EntryEmployee)
            .Include(s => s.ExitEmployee)
            .Include(s => s.Payment)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<ParkingSession?> GetActiveByVehicleNumberAsync(string registrationNumber, CancellationToken ct = default)
    {
        var reg = registrationNumber.Trim().ToUpperInvariant();
        return await Db.ParkingSessions
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.EntryEmployee)
            .FirstOrDefaultAsync(s =>
                s.Status == ParkingSessionStatus.Active &&
                s.Vehicle.RegistrationNumber == reg, ct);
    }

    public async Task<ParkingSession?> GetByReceiptNumberAsync(string receiptNumber, CancellationToken ct = default)
    {
        var receipt = receiptNumber.Trim().ToUpperInvariant();
        return await Db.ParkingSessions
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.EntryEmployee)
            .Include(s => s.ExitEmployee)
            .Include(s => s.Payment)
            .FirstOrDefaultAsync(s => s.ReceiptNumber == receipt, ct);
    }

    public async Task<IReadOnlyList<ParkingSession>> GetActiveSessionsAsync(string? search, Guid? vehicleTypeId, CancellationToken ct = default)
    {
        var query = Db.ParkingSessions
            .AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.EntryEmployee)
            .Where(s => s.Status == ParkingSessionStatus.Active);

        if (vehicleTypeId.HasValue)
            query = query.Where(s => s.VehicleTypeId == vehicleTypeId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(s =>
                s.Vehicle.RegistrationNumber.Contains(term) ||
                s.ReceiptNumber.Contains(term));
        }

        return await query.OrderByDescending(s => s.EntryTime).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ParkingSession>> GetHistoryAsync(DateTimeOffset? from, DateTimeOffset? to, Guid? vehicleTypeId, string? search, CancellationToken ct = default)
    {
        var query = Db.ParkingSessions
            .AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.Payment)
            .Where(s => s.Status == ParkingSessionStatus.Completed);

        if (from.HasValue)
            query = query.Where(s => s.ExitTime >= from.Value);
        if (to.HasValue)
            query = query.Where(s => s.ExitTime <= to.Value);
        if (vehicleTypeId.HasValue)
            query = query.Where(s => s.VehicleTypeId == vehicleTypeId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToUpperInvariant();
            query = query.Where(s =>
                s.Vehicle.RegistrationNumber.Contains(term) ||
                s.ReceiptNumber.Contains(term));
        }

        return await query.OrderByDescending(s => s.ExitTime).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<ParkingSession>> GetRecentActivityAsync(int count, CancellationToken ct = default)
        => await Db.ParkingSessions
            .AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.VehicleType)
            .Include(s => s.EntryEmployee)
            .Include(s => s.ExitEmployee)
            .Include(s => s.Payment)
            .OrderByDescending(s => s.ExitTime ?? s.EntryTime)
            .Take(count)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ParkingSession>> GetEnteredSinceAsync(DateTimeOffset sinceUtc, CancellationToken ct = default)
        => await Db.ParkingSessions
            .AsNoTracking()
            .Where(s => s.EntryTime >= sinceUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ParkingSession>> GetCompletedSinceAsync(DateTimeOffset sinceUtc, CancellationToken ct = default)
        => await Db.ParkingSessions
            .AsNoTracking()
            .Include(s => s.Payment)
            .Where(s => s.Status == ParkingSessionStatus.Completed && s.ExitTime >= sinceUtc)
            .ToListAsync(ct);

    public async Task<string> GenerateNextReceiptNumberAsync(int year, CancellationToken ct = default)
    {
        var nextVal = await Db.Database
            .SqlQueryRaw<long>("SELECT nextval('receipt_number_seq') AS \"Value\"")
            .SingleAsync(ct);
        return $"PK-{year}-{nextVal:D5}";
    }
}

public class BillingConfigurationRepository(ParkwiseDbContext db) : Repository<BillingConfiguration>(db), IBillingConfigurationRepository
{
    public async Task<BillingConfiguration?> GetEffectiveConfigAsync(Guid vehicleTypeId, CancellationToken ct = default)
    {
        var specific = await Db.BillingConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.VehicleTypeId == vehicleTypeId && b.IsActive, ct);

        if (specific is not null) return specific;

        return await Db.BillingConfigurations
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.VehicleTypeId == null && b.IsActive, ct);
    }

    public async Task<IReadOnlyList<BillingConfiguration>> GetActiveConfigurationsAsync(CancellationToken ct = default)
        => await Db.BillingConfigurations
            .AsNoTracking()
            .Include(b => b.VehicleType)
            .Where(b => b.IsActive)
            .OrderBy(b => b.VehicleTypeId.HasValue)
            .ToListAsync(ct);

    public async Task<int> GetNextVersionAsync(Guid? vehicleTypeId, CancellationToken ct = default)
    {
        var maxVersion = await Db.BillingConfigurations
            .Where(b => b.VehicleTypeId == vehicleTypeId)
            .MaxAsync(b => (int?)b.Version, ct);

        return (maxVersion ?? 0) + 1;
    }
}
