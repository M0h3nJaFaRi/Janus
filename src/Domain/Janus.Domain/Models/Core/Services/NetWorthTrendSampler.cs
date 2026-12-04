namespace Janus.Domain.Models.Core.Services;

/// <summary>Sample dates for net-worth trend (RPT-06).</summary>
public static class NetWorthTrendSampler
{
    public const int MaxPoints = 60;

    /// <summary>Civil month-end dates from <paramref name="from"/> through <paramref name="to"/> (inclusive), capped.</summary>
    public static IReadOnlyList<DateOnly> EnumerateMonthEnds(DateOnly from, DateOnly to)
    {
        if (to < from)
            throw new ArgumentException("End date must be on or after start date.");

        var points = new List<DateOnly>();
        var cursor = new DateOnly(from.Year, from.Month, 1);
        var endMonth = new DateOnly(to.Year, to.Month, 1);

        while (cursor <= endMonth)
        {
            var monthEnd = LastDayOfMonth(cursor);
            if (monthEnd >= from && monthEnd <= to)
                points.Add(monthEnd);
            else if (monthEnd > to && points.Count == 0)
                points.Add(to);

            cursor = cursor.AddMonths(1);
            if (points.Count >= MaxPoints)
                break;
        }

        if (points.Count == 0)
            points.Add(to);

        if (points[^1] != to && points.Count < MaxPoints && !points.Contains(to))
            points.Add(to);

        return points;
    }

    private static DateOnly LastDayOfMonth(DateOnly firstOfMonth) =>
        firstOfMonth.AddMonths(1).AddDays(-1);
}