using Parkwise.Api.Domain.Entities;
using Parkwise.Api.Domain.Enums;
using Parkwise.Api.DTOs;
using Parkwise.Api.Services.Interfaces;

namespace Parkwise.Api.Services.Implementations;

public class BillingCalculatorService : IBillingCalculatorService
{
    public ExitCalculationPreviewDto Calculate(DateTimeOffset entryTime, DateTimeOffset exitTime, BillingConfiguration config)
    {
        var rawMinutes = (int)Math.Max(1, Math.Ceiling((exitTime - entryTime).TotalMinutes));
        var interval = Math.Max(1, config.IntervalMinutes);
        var roundToMins = Math.Max(1, config.RoundDurationToMinutes);

        // Apply grace period only when exceeding a completed interval boundary
        var effectiveMinutes = rawMinutes;
        if (config.GraceMinutes > 0 && rawMinutes > interval)
        {
            var remainder = rawMinutes % interval;
            if (remainder > 0 && remainder <= config.GraceMinutes)
            {
                effectiveMinutes = rawMinutes - remainder;
            }
        }

        var billableMinutes = ApplyDurationRounding(effectiveMinutes, roundToMins, config.DurationRoundingMode);
        if (billableMinutes <= 0)
            billableMinutes = roundToMins;

        var rawAmount = (decimal)billableMinutes / interval * config.RateAmount;
        var roundedAmount = ApplyAmountRounding(rawAmount, Math.Max(1, config.RoundAmountTo), config.AmountRoundingMode);

        var summary = $"{FormatInterval(interval)} · {config.DurationRoundingMode}";

        return new ExitCalculationPreviewDto(
            rawMinutes,
            billableMinutes,
            config.RateAmount,
            interval,
            summary,
            roundedAmount,
            config.Version);
    }

    private static int ApplyDurationRounding(int minutes, int step, RoundingMode mode)
    {
        if (mode == RoundingMode.Exact || step <= 1) return minutes;

        var ratio = (double)minutes / step;
        return mode switch
        {
            RoundingMode.Ceiling => (int)Math.Ceiling(ratio) * step,
            RoundingMode.Floor => (int)Math.Floor(ratio) * step,
            RoundingMode.Nearest => (int)Math.Round(ratio, MidpointRounding.AwayFromZero) * step,
            _ => minutes
        };
    }

    private static decimal ApplyAmountRounding(decimal amount, int step, RoundingMode mode)
    {
        if (mode == RoundingMode.Exact || step <= 1) return Math.Round(amount, 2, MidpointRounding.AwayFromZero);

        var ratio = amount / step;
        return mode switch
        {
            RoundingMode.Ceiling => Math.Ceiling(ratio) * step,
            RoundingMode.Floor => Math.Floor(ratio) * step,
            RoundingMode.Nearest => Math.Round(ratio, MidpointRounding.AwayFromZero) * step,
            _ => Math.Round(amount, 2, MidpointRounding.AwayFromZero)
        };
    }

    private static string FormatInterval(int minutes) => minutes switch
    {
        1440 => "24 hours",
        720 => "12 hours",
        60 => "1 hour",
        _ when minutes % 60 == 0 => $"{minutes / 60} hours",
        _ => $"{minutes} mins"
    };
}
