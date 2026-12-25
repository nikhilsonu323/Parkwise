using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.Repositories.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByIdentifierWithRolesAsync(string identifier, CancellationToken ct = default);
    Task<Employee?> GetByIdWithRolesAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Employee>> GetAllWithRolesAsync(CancellationToken ct = default);
    Task<string> GenerateNextEmployeeCodeAsync(CancellationToken ct = default);
}

public interface IRoleRepository : IRepository<Role>
{
    Task<Role?> GetByIdWithPrivilegesAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Role>> GetAllWithPrivilegesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Privilege>> GetAllPrivilegesAsync(CancellationToken ct = default);
}

public interface IVehicleTypeRepository : IRepository<VehicleType>
{
    Task<IReadOnlyList<VehicleType>> GetOrderedAsync(bool activeOnly, CancellationToken ct = default);
}

public interface IParkingSessionRepository : IRepository<ParkingSession>
{
    Task<ParkingSession?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<ParkingSession?> GetActiveByVehicleNumberAsync(string registrationNumber, CancellationToken ct = default);
    Task<ParkingSession?> GetByReceiptNumberAsync(string receiptNumber, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSession>> GetActiveSessionsAsync(string? search, Guid? vehicleTypeId, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSession>> GetHistoryAsync(DateTimeOffset? from, DateTimeOffset? to, Guid? vehicleTypeId, string? search, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSession>> GetRecentActivityAsync(int count, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSession>> GetEnteredSinceAsync(DateTimeOffset sinceUtc, CancellationToken ct = default);
    Task<IReadOnlyList<ParkingSession>> GetCompletedSinceAsync(DateTimeOffset sinceUtc, CancellationToken ct = default);
    Task<string> GenerateNextReceiptNumberAsync(int year, CancellationToken ct = default);
}

public interface IBillingConfigurationRepository : IRepository<BillingConfiguration>
{
    Task<BillingConfiguration?> GetEffectiveConfigAsync(Guid vehicleTypeId, CancellationToken ct = default);
    Task<IReadOnlyList<BillingConfiguration>> GetActiveConfigurationsAsync(CancellationToken ct = default);
    Task<int> GetNextVersionAsync(Guid? vehicleTypeId, CancellationToken ct = default);
}
