using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class BudgetRoundUpCalculatorTests
{
    [Theory]
    [InlineData(47_500, 10_000, 2_500)]
    [InlineData(50_000, 10_000, 0)]
    [InlineData(1, 10_000, 9_999)]
    public void ComputeRoundUpSpare_matches_increment(decimal amount, decimal increment, decimal expected)
    {
        Assert.Equal(expected, BudgetRoundUpCalculator.ComputeRoundUpSpare(amount, increment));
    }
}