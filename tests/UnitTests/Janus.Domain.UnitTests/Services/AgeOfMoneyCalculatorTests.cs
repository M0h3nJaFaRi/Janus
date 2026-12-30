using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class AgeOfMoneyCalculatorTests
{
    [Fact]
    public void Compute_fifo_age_is_weighted_average_days()
    {
        var inflows = new List<AgeOfMoneyCalculator.Flow> { new(new DateOnly(2026, 1, 1), 100m) };
        var outflows = new List<AgeOfMoneyCalculator.Flow> { new(new DateOnly(2026, 1, 11), 100m) };

        var result = AgeOfMoneyCalculator.Compute(inflows, outflows);

        Assert.Equal(10, result.AgeOfMoneyDays);
    }
}