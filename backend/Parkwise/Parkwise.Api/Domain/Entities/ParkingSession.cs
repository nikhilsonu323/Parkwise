using Parkwise.Api.Domain.Common;
using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Domain.Entities;

public class ParkingSession : AuditableEntity
{
    public string ReceiptNumber { get; set; } = string.Empty;

    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public Guid VehicleTypeId { get; set; }
    public VehicleType VehicleType { get; set; } = null!;

    public DateTimeOffset EntryTime { get; set; }
    public DateTimeOffset? ExitTime { get; set; }
    public ParkingSessionStatus Status { get; set; } = ParkingSessionStatus.Active;

    public Guid EnteredBy { get; set; }
    public Employee EntryEmployee { get; set; } = null!;

    public Guid? ExitedBy { get; set; }
    public Employee? ExitEmployee { get; set; }

    public int? CalculatedDurationMinutes { get; set; }
    public int? BillableDurationMinutes { get; set; }
    public int? BillingConfigVersion { get; set; }

    public decimal? CalculatedAmount { get; set; }
    public decimal? FinalAmount { get; set; }

    public bool IsOverridden { get; set; }
    public string? OverrideReason { get; set; }
    public Guid? OverriddenBy { get; set; }
    public Employee? OverriddenByEmployee { get; set; }

    public string? Remarks { get; set; }

    public Payment? Payment { get; set; }
}
