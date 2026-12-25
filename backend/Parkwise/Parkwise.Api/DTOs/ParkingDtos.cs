using Parkwise.Api.Domain.Enums;

namespace Parkwise.Api.DTOs;

public record VehicleTypeDto(
    Guid Id,
    string Name,
    string IconKey,
    int SortOrder,
    bool IsActive);

public record CreateVehicleEntryRequest(
    string RegistrationNumber,
    Guid VehicleTypeId,
    string? Remarks);

public record ParkingSessionDto(
    Guid Id,
    string ReceiptNumber,
    string RegistrationNumber,
    Guid VehicleTypeId,
    string VehicleTypeName,
    string VehicleTypeIconKey,
    DateTimeOffset EntryTime,
    DateTimeOffset? ExitTime,
    ParkingSessionStatus Status,
    string EnteredByName,
    string? ExitedByName,
    int? CalculatedDurationMinutes,
    int? BillableDurationMinutes,
    decimal? CalculatedAmount,
    decimal? FinalAmount,
    bool IsOverridden,
    string? OverrideReason,
    PaymentMethod? PaymentMethod,
    DateTimeOffset? PaidAt,
    string? Remarks);

public record ExitCalculationPreviewDto(
    int ActualDurationMinutes,
    int BillableDurationMinutes,
    decimal RateAmount,
    int IntervalMinutes,
    string RoundingSummary,
    decimal CalculatedAmount,
    int BillingConfigVersion);

public record ExitLookupResponse(
    ParkingSessionDto Session,
    ExitCalculationPreviewDto Preview);

public record CompleteExitRequest(
    PaymentMethod PaymentMethod,
    decimal? OverrideAmount,
    string? OverrideReason);

public record DashboardSummaryDto(
    decimal TodayCollection,
    int CurrentlyParkedCount,
    int VehiclesTodayCount,
    int ExitedTodayCount,
    IReadOnlyList<ParkingSessionDto> RecentActivity);
