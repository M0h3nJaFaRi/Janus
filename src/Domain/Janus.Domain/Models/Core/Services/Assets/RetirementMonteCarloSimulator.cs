namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>AST-13 seeded Monte Carlo projection toward financial independence.</summary>
public static class RetirementMonteCarloSimulator
{
    public sealed record Assumptions(
        int SimulationCount,
        int HorizonMonths,
        decimal StartingPortfolio,
        decimal MonthlyContribution,
        decimal AnnualMeanReturnPercent,
        decimal AnnualVolatilityPercent,
        decimal AnnualInflationPercent,
        decimal SafeWithdrawalRatePercent,
        int RandomSeed);

    public sealed record PathPercentiles(
        decimal P10EndingBalance,
        decimal P50EndingBalance,
        decimal P90EndingBalance);

    public sealed record Result(
        Assumptions Assumptions,
        int PathsSimulated,
        decimal SuccessRatePercent,
        PathPercentiles EndingBalancePercentiles,
        decimal MedianMonthsToTarget,
        IReadOnlyList<decimal> SampleEndingBalancesFirst10);

    public static Result Simulate(Assumptions assumptions)
    {
        ArgumentNullException.ThrowIfNull(assumptions);
        if (assumptions.SimulationCount <= 0)
            throw new ArgumentOutOfRangeException(nameof(assumptions));

        var rng = new SeededRandomSource(assumptions.RandomSeed);
        var monthlyMean = assumptions.AnnualMeanReturnPercent / 100m / 12m;
        var monthlyVol = assumptions.AnnualVolatilityPercent / 100m / (decimal)Math.Sqrt(12d);
        var monthlyInflation = assumptions.AnnualInflationPercent / 100m / 12m;
        var target = assumptions.StartingPortfolio <= 0m
            ? assumptions.MonthlyContribution * 12m * 25m
            : assumptions.StartingPortfolio * (100m / assumptions.SafeWithdrawalRatePercent);

        var endingBalances = new List<decimal>(assumptions.SimulationCount);
        var success = 0;
        var monthsToTarget = new List<int>();

        for (var path = 0; path < assumptions.SimulationCount; path++)
        {
            var balance = assumptions.StartingPortfolio;
            var contribution = assumptions.MonthlyContribution;
            var monthsHit = -1;

            for (var month = 1; month <= assumptions.HorizonMonths; month++)
            {
                var shock = (decimal)rng.NextStandardNormal();
                var returnRate = monthlyMean + monthlyVol * shock;
                balance = balance * (1m + returnRate) + contribution;
                contribution *= 1m + monthlyInflation;

                if (monthsHit < 0 && balance >= target)
                    monthsHit = month;
            }

            endingBalances.Add(balance);
            if (balance >= target)
            {
                success++;
                if (monthsHit > 0)
                    monthsToTarget.Add(monthsHit);
            }
        }

        endingBalances.Sort();
        var p10 = Percentile(endingBalances, 0.10m);
        var p50 = Percentile(endingBalances, 0.50m);
        var p90 = Percentile(endingBalances, 0.90m);
        var successRate = (decimal)success / assumptions.SimulationCount * 100m;
        var medianMonths = monthsToTarget.Count == 0
            ? assumptions.HorizonMonths
            : monthsToTarget.OrderBy(m => m).ElementAt(monthsToTarget.Count / 2);

        return new Result(
            assumptions,
            assumptions.SimulationCount,
            Math.Round(successRate, 4, MidpointRounding.ToEven),
            new PathPercentiles(p10, p50, p90),
            medianMonths,
            endingBalances.Take(10).ToList());
    }

    private static decimal Percentile(IReadOnlyList<decimal> sortedAsc, decimal fraction)
    {
        if (sortedAsc.Count == 0)
            return 0m;

        var index = (int)Math.Floor((double)((sortedAsc.Count - 1) * fraction));
        index = Math.Clamp(index, 0, sortedAsc.Count - 1);
        return sortedAsc[index];
    }
}