using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class FinancialHealthScoreCalculatorTests
{
    [Fact]
    public void Compute_weights_sum_to_total()
    {
        var result = FinancialHealthScoreCalculator.Compute(
            new FinancialHealthScoreCalculator.Input(3m, 90m, 20m, 15m));

        Assert.Equal(4, result.Components.Count);
        Assert.Equal(result.Components.Sum(c => c.WeightedScore), result.TotalScore);
        Assert.InRange(result.TotalScore, 0m, 100m);
    }
}