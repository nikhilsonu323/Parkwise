using Parkwise.Api.Domain.Common;
using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Domain.Entities;

public class BillingConfiguration : AuditableEntity
{
    /// <summary>
    /// Null indicates the global default configuration; non-null overrides for a specific VehicleType.
    /// </summary>
    public Guid? VehicleTypeId { get; set; }
    public VehicleType? VehicleType { get; set; }

    public decimal RateAmount { get; set; }
    public int IntervalMinutes { get; set; } = 1440;
    public RoundingMode DurationRoundingMode { get; set; } = RoundingMode.Ceiling;
    public int RoundDurationToMinutes { get; set; } = 1440;
    public RoundingMode AmountRoundingMode { get; set; } = RoundingMode.Exact;
    public int RoundAmountTo { get; set; } = 1;
    public int GraceMinutes { get; set; }
    public int Version { get; set; } = 1;
    public bool IsActive { get; set; } = true;
}
