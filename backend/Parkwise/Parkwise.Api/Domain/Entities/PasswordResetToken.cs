using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Domain.Entities;

public class PasswordResetToken
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public string CodeHash { get; set; } = string.Empty;
    public ResetTokenChannel Channel { get; set; }
    public DateTimeOffset ExpiresAt { get; set; }
    public DateTimeOffset? UsedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
