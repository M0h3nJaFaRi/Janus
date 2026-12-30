namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>Compares personal XIRR to simple annualized benchmark assumptions (AST-10).</summary>
public static class InvestmentBenchmarkComparator
{
    public sealed record BenchmarkInput(string Code, string Label, decimal AnnualRatePercent);

    public sealed record BenchmarkResult(
        string Code,
        string Label,
        decimal AnnualRatePercent,
        decimal SpreadVersusPersonalPercent,
        decimal CompoundedReturnPercent);

    public sealed record ComparisonResult(
        decimal PersonalAnnualRatePercent,
        decimal PeriodYears,
        IReadOnlyList<BenchmarkResult> Benchmarks);

    /// <summary>
    /// Returns benchmark compounded return over <paramref name="periodYears"/> and spread vs personal rate (percentage points).
    /// </summary>
    public static ComparisonResult Compare(
        decimal personalAnnualRate,
        decimal periodYears,
        IReadOnlyList<BenchmarkInput> benchmarks)
    {
        ArgumentNullException.ThrowIfNull(benchmarks);
        var personalPercent = personalAnnualRate * 100m;
        var rows = new List<BenchmarkResult>(benchmarks.Count);

        foreach (var benchmark in benchmarks)
        {
            var annualDecimal = benchmark.AnnualRatePercent / 100m;
            var compounded = periodYears <= 0m
                ? benchmark.AnnualRatePercent
                : (decimal)(Math.Pow(1d + (double)annualDecimal, (double)periodYears) - 1d) * 100m;

            rows.Add(new BenchmarkResult(
                benchmark.Code,
                benchmark.Label,
                benchmark.AnnualRatePercent,
                personalPercent - benchmark.AnnualRatePercent,
                Math.Round(compounded, 6, MidpointRounding.ToEven)));
        }

        return new ComparisonResult(
            Math.Round(personalPercent, 6, MidpointRounding.ToEven),
            periodYears,
            rows);
    }

    public static decimal ComputePeriodYears(DateOnly from, DateOnly to)
    {
        var days = to.DayNumber - from.DayNumber;
        return days <= 0 ? 0m : days / 365m;
    }
}