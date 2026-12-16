namespace Janus.Domain.Models.Core.Services;

/// <summary>Median and MAD helpers for anomaly detection (ING-06).</summary>
public static class RobustStatistics
{
    public static decimal Median(IReadOnlyList<decimal> values)
    {
        if (values.Count == 0)
            return 0m;

        var sorted = values.OrderBy(v => v).ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) / 2m;
    }

    public static decimal MedianAbsoluteDeviation(IReadOnlyList<decimal> values, decimal median)
    {
        if (values.Count == 0)
            return 0m;

        var deviations = values.Select(v => Math.Abs(v - median)).OrderBy(v => v).ToList();
        var mid = deviations.Count / 2;
        return deviations.Count % 2 == 1
            ? deviations[mid]
            : (deviations[mid - 1] + deviations[mid]) / 2m;
    }
}