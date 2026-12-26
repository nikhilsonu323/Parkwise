using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Data;

public static class PrivilegeKeys
{
    public const string DashboardView = "dashboard.view";
    public const string EntryCreate = "entry.create";
    public const string ExitProcess = "exit.process";
    public const string ParkedView = "parked.view";
    public const string HistoryView = "history.view";
    public const string AnalyticsView = "analytics.view";
    public const string BillingManage = "billing.manage";
    public const string BillingOverride = "billing.override";
    public const string VehicleTypesManage = "vehicle_types.manage";
    public const string EmployeesManage = "employees.manage";
    public const string RolesManage = "roles.manage";
    public const string AuditView = "audit.view";
}

public static class DbSeeder
{
    public static async Task SeedAsync(ParkwiseDbContext db, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;

        // 1. Seed Privileges
        var desiredPrivileges = new (string Key, string Module, string Desc)[]
        {
            (PrivilegeKeys.DashboardView, "Dashboard", "View operational dashboard KPIs"),
            (PrivilegeKeys.EntryCreate, "Operations", "Register vehicle entries and print entry slips"),
            (PrivilegeKeys.ExitProcess, "Operations", "Process vehicle exits and record payments"),
            (PrivilegeKeys.ParkedView, "Operations", "View currently parked vehicles"),
            (PrivilegeKeys.HistoryView, "Reports", "View historical parking sessions and receipts"),
            (PrivilegeKeys.AnalyticsView, "Reports", "View daily and date-range revenue analytics"),
            (PrivilegeKeys.BillingManage, "Billing", "Configure global and vehicle-specific billing rules"),
            (PrivilegeKeys.BillingOverride, "Billing", "Override calculated duration or parking amount"),
            (PrivilegeKeys.VehicleTypesManage, "Configuration", "Add, edit and toggle dynamic vehicle types"),
            (PrivilegeKeys.EmployeesManage, "AccessControl", "Add, edit and deactivate employee accounts"),
            (PrivilegeKeys.RolesManage, "AccessControl", "Create custom roles and assign privileges"),
            (PrivilegeKeys.AuditView, "Audit", "View system audit logs and override history")
        };

        var existingKeys = await db.Privileges.Select(p => p.Key).ToListAsync(ct);
        foreach (var (key, module, desc) in desiredPrivileges)
        {
            if (!existingKeys.Contains(key))
            {
                db.Privileges.Add(new Privilege
                {
                    Id = Guid.NewGuid(),
                    Key = key,
                    Module = module,
                    Description = desc
                });
            }
        }
        await db.SaveChangesAsync(ct);

        var allPrivileges = await db.Privileges.ToListAsync(ct);

        // 2. Seed Default Roles
        if (!await db.Roles.AnyAsync(ct))
        {
            var adminRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                Description = "Full system access",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = now
            };
            var operatorRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Parking Operator",
                Description = "Vehicle entry, exit, parked tracking and payment operations",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = now
            };
            var viewerRole = new Role
            {
                Id = Guid.NewGuid(),
                Name = "Viewer",
                Description = "Read-only access to dashboard, parked list, history and analytics",
                IsSystemRole = true,
                IsActive = true,
                CreatedAt = now
            };

            db.Roles.AddRange(adminRole, operatorRole, viewerRole);

            foreach (var p in allPrivileges)
            {
                db.RolePrivileges.Add(new RolePrivilege { RoleId = adminRole.Id, PrivilegeId = p.Id });
            }

            var operatorKeys = new HashSet<string>
            {
                PrivilegeKeys.DashboardView,
                PrivilegeKeys.EntryCreate,
                PrivilegeKeys.ExitProcess,
                PrivilegeKeys.ParkedView,
                PrivilegeKeys.HistoryView
            };
            foreach (var p in allPrivileges.Where(x => operatorKeys.Contains(x.Key)))
            {
                db.RolePrivileges.Add(new RolePrivilege { RoleId = operatorRole.Id, PrivilegeId = p.Id });
            }

            var viewerKeys = new HashSet<string>
            {
                PrivilegeKeys.DashboardView,
                PrivilegeKeys.ParkedView,
                PrivilegeKeys.HistoryView,
                PrivilegeKeys.AnalyticsView
            };
            foreach (var p in allPrivileges.Where(x => viewerKeys.Contains(x.Key)))
            {
                db.RolePrivileges.Add(new RolePrivilege { RoleId = viewerRole.Id, PrivilegeId = p.Id });
            }

            await db.SaveChangesAsync(ct);

            // 3. Seed Initial Admin Employee (Temporary password: Parkwise@123, MustChangePassword = true)
            if (!await db.Employees.AnyAsync(ct))
            {
                var hasher = new PasswordHasher<Employee>();
                var admin = new Employee
                {
                    Id = Guid.NewGuid(),
                    EmployeeCode = "PK_001",
                    FullName = "Nikhil Kumar",
                    Phone = "+916301597901",
                    Email = "nikhilsonu323@gmail.com",
                    MustChangePassword = false,
                    IsActive = true,
                    CreatedAt = now
                };
                admin.PasswordHash = hasher.HashPassword(admin, "Parkwise@123");

                db.Employees.Add(admin);
                db.EmployeeRoles.Add(new EmployeeRole { EmployeeId = admin.Id, RoleId = adminRole.Id });
                await db.SaveChangesAsync(ct);
            }
        }

        // 4. Seed Default Vehicle Types
        if (!await db.VehicleTypes.AnyAsync(ct))
        {
            db.VehicleTypes.AddRange(
                new VehicleType { Id = Guid.NewGuid(), Name = "Bus", IconKey = "directions_bus", SortOrder = 1, IsActive = true, CreatedAt = now },
                new VehicleType { Id = Guid.NewGuid(), Name = "Lorry", IconKey = "local_shipping", SortOrder = 2, IsActive = true, CreatedAt = now },
                new VehicleType { Id = Guid.NewGuid(), Name = "Other", IconKey = "directions_car", SortOrder = 3, IsActive = true, CreatedAt = now }
            );
            await db.SaveChangesAsync(ct);
        }

        // 5. Seed Global Default Billing Configuration (₹100 / 24 hours, Ceiling to 24 hours)
        if (!await db.BillingConfigurations.AnyAsync(b => b.VehicleTypeId == null && b.IsActive, ct))
        {
            db.BillingConfigurations.Add(new BillingConfiguration
            {
                Id = Guid.NewGuid(),
                VehicleTypeId = null,
                RateAmount = 100.00m,
                IntervalMinutes = 1440,
                DurationRoundingMode = RoundingMode.Ceiling,
                RoundDurationToMinutes = 1440,
                AmountRoundingMode = RoundingMode.Exact,
                RoundAmountTo = 1,
                GraceMinutes = 0,
                Version = 1,
                IsActive = true,
                CreatedAt = now
            });
            await db.SaveChangesAsync(ct);
        }
    }
}
