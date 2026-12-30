using Janus.Domain.Models.Core.Services.Assets;

namespace Janus.Domain.UnitTests.Assets;

public sealed class RetirementMonteCarloSimulatorTests
{
    [Fact]
    public void Simulate_same_seed_is_reproducible()
    {
        var assumptions = new RetirementMonteCarloSimulator.Assumptions(
            SimulationCount: 200,
            HorizonMonths: 120,
            StartingPortfolio: 500_000_000m,
            MonthlyContribution: 10_000_000m,
            AnnualMeanReturnPercent: 18m,
            AnnualVolatilityPercent: 12m,
            AnnualInflationPercent: 25m,
            SafeWithdrawalRatePercent: 4m,
            RandomSeed: 42);

        var first = RetirementMonteCarloSimulator.Simulate(assumptions);
        var second = RetirementMonteCarloSimulator.Simulate(assumptions);

        Assert.Equal(first.SuccessRatePercent, second.SuccessRatePercent);
        Assert.Equal(first.EndingBalancePercentiles.P50EndingBalance, second.EndingBalancePercentiles.P50EndingBalance);
        Assert.Equal(first.SampleEndingBalancesFirst10, second.SampleEndingBalancesFirst10);
    }
}