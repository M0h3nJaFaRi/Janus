namespace Janus.Domain.Models.Core.Services;

/// <summary>Pure cash-flow forecast math (OBL-11, ADR 0011).</summary>
public static class CashFlowForecastEngine
{
    public const int DefaultHorizonDays = 365;
    public const int DailyBucketDays = 90;

    /// <summary>Builds daily then weekly projected liquid balances.</summary>
    public static CashFlowForecastResult Build(
        DateOnly asOfOn,
        int horizonDays,
        string functionalCurrencyCode,
        decimal openingLiquidBalance,
        IReadOnlyList<CashFlowForecastMovement> movements)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(functionalCurrencyCode);
        if (horizonDays < 1)
            throw new ArgumentOutOfRangeException(nameof(horizonDays));

        var horizonEnd = asOfOn.AddDays(horizonDays);
        var inHorizon = movements
            .Where(m => m.DueOn >= asOfOn && m.DueOn <= horizonEnd)
            .ToList();

        var netByDate = inHorizon
            .GroupBy(m => m.DueOn)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.FunctionalImpact));

        var dailyClosings = new Dictionary<DateOnly, decimal>();
        var balance = openingLiquidBalance;
        decimal lowest = balance;
        DateOnly? lowestOn = asOfOn;

        for (var offset = 0; offset <= horizonDays; offset++)
        {
            var day = asOfOn.AddDays(offset);
            if (netByDate.TryGetValue(day, out var net))
                balance += net;

            dailyClosings[day] = balance;

            if (balance < lowest)
            {
                lowest = balance;
                lowestOn = day;
            }
        }

        var buckets = new List<CashFlowForecastBucket>();
        for (var offset = 0; offset <= Math.Min(horizonDays, DailyBucketDays); offset++)
        {
            var day = asOfOn.AddDays(offset);
            var opening = offset == 0 ? openingLiquidBalance : dailyClosings[day.AddDays(-1)];
            var net = netByDate.TryGetValue(day, out var movement) ? movement : 0m;
            buckets.Add(new CashFlowForecastBucket(day, day, false, opening, dailyClosings[day], net));
        }

        if (horizonDays > DailyBucketDays)
        {
            var cursor = asOfOn.AddDays(DailyBucketDays + 1);
            while (cursor <= horizonEnd)
            {
                var weekEnd = cursor.AddDays(6);
                if (weekEnd > horizonEnd)
                    weekEnd = horizonEnd;

                var opening = dailyClosings[cursor.AddDays(-1)];
                var net = 0m;
                for (var day = cursor; day <= weekEnd; day = day.AddDays(1))
                {
                    if (netByDate.TryGetValue(day, out var movement))
                        net += movement;
                }

                buckets.Add(new CashFlowForecastBucket(cursor, weekEnd, true, opening, dailyClosings[weekEnd], net));
                cursor = weekEnd.AddDays(1);
            }
        }

        var shortfalls = BuildShortfallWindows(asOfOn, horizonEnd, openingLiquidBalance, netByDate);

        return new CashFlowForecastResult(
            asOfOn,
            horizonDays,
            functionalCurrencyCode.Trim().ToUpperInvariant(),
            openingLiquidBalance,
            lowest,
            lowestOn,
            shortfalls,
            buckets,
            inHorizon);
    }

    private static IReadOnlyList<CashFlowShortfallWindow> BuildShortfallWindows(
        DateOnly asOfOn,
        DateOnly horizonEnd,
        decimal opening,
        IReadOnlyDictionary<DateOnly, decimal> netByDate)
    {
        var windows = new List<CashFlowShortfallWindow>();
        var balance = opening;
        DateOnly? windowStart = null;

        for (var day = asOfOn; day <= horizonEnd; day = day.AddDays(1))
        {
            if (netByDate.TryGetValue(day, out var movement))
                balance += movement;

            if (balance < 0m)
            {
                windowStart ??= day;
            }
            else if (windowStart is { } start)
            {
                windows.Add(new CashFlowShortfallWindow(start, day.AddDays(-1)));
                windowStart = null;
            }
        }

        if (windowStart is { } openStart)
            windows.Add(new CashFlowShortfallWindow(openStart, horizonEnd));

        return windows;
    }
}