using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Domain.Entities;

public class Payment
{
    public Guid Id { get; set; }

    public Guid ParkingSessionId { get; set; }
    public ParkingSession ParkingSession { get; set; } = null!;

    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Completed;

    public Guid CollectedBy { get; set; }
    public Employee CollectedByEmployee { get; set; } = null!;

    public DateTimeOffset PaidAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class AuditLog
{
    public Guid Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? OldValuesJson { get; set; }
    public string? NewValuesJson { get; set; }
    public string? Reason { get; set; }

    public Guid PerformedBy { get; set; }
    public Employee PerformedByEmployee { get; set; } = null!;

    public DateTimeOffset CreatedAt { get; set; }
}
