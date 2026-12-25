namespace Parkwise.Api.Domain.Common;

/// <summary>
/// Base class for mutable entities that track creation and modification metadata.
/// </summary>
public abstract class AuditableEntity
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? ModifiedAt { get; set; }
    public Guid? ModifiedBy { get; set; }
}
