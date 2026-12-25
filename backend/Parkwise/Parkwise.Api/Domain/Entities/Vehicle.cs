using Parkwise.Api.Domain.Common;

namespace Parkwise.Api.Domain.Entities;

public class VehicleType : AuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string IconKey { get; set; } = "directions_car";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public ICollection<BillingConfiguration> BillingConfigurations { get; set; } = new List<BillingConfiguration>();
}

public class Vehicle : AuditableEntity
{
    public string RegistrationNumber { get; set; } = string.Empty;
    public Guid VehicleTypeId { get; set; }
    public VehicleType VehicleType { get; set; } = null!;

    public ICollection<ParkingSession> ParkingSessions { get; set; } = new List<ParkingSession>();
}
