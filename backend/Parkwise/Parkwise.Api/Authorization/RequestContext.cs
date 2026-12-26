namespace Parkwise.Api.Authorization;

public interface IRequestContext
{
    Guid UserId { get; }
    string EmployeeCode { get; }
    IReadOnlySet<string> Privileges { get; }
    bool HasPrivilege(string privilegeKey);
}

public sealed class RequestContext : IRequestContext
{
    private Guid? _userId;

    public Guid UserId => _userId ?? throw new UnauthorizedAccessException("Authenticated user context is not available.");
    public string EmployeeCode { get; private set; } = string.Empty;
    public IReadOnlySet<string> Privileges { get; private set; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public bool HasPrivilege(string privilegeKey) => Privileges.Contains(privilegeKey);

    internal void Initialize(Guid userId, string employeeCode, IReadOnlySet<string> privileges)
    {
        _userId = userId;
        EmployeeCode = employeeCode;
        Privileges = privileges;
    }
}
