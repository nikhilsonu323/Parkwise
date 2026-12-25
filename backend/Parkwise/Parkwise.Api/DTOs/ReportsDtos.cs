namespace Parkwise.Api.DTOs;

public record ParkingHistoryResponse(
    decimal TotalCollection,
    int TotalSessions,
    decimal CashTotal,
    decimal UpiTotal,
    IReadOnlyList<ParkingSessionDto> Sessions);

public record DailyRevenuePointDto(
    string DateLabel,
    decimal TotalAmount,
    decimal CashAmount,
    decimal UpiAmount,
    int SessionsCount);

public record RevenueAnalyticsDto(
    decimal TotalCollection,
    int CompletedSessions,
    decimal CashTotal,
    decimal UpiTotal,
    double CashPercentage,
    double UpiPercentage,
    IReadOnlyList<DailyRevenuePointDto> DailyTrend);
