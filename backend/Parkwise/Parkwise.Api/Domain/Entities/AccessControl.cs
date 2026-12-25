using Parkwise.Api.Domain.Common;

namespace Parkwise.Api.Domain.Entities;

public class Role : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<EmployeeRole> EmployeeRoles { get; set; } = new List<EmployeeRole>();
    public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();
}

public class Privilege
{
    public Guid Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<RolePrivilege> RolePrivileges { get; set; } = new List<RolePrivilege>();
}

public class EmployeeRole
{
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
}

public class RolePrivilege
{
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public Guid PrivilegeId { get; set; }
    public Privilege Privilege { get; set; } = null!;
}
