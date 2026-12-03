using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class BudgetRolloverCalculatorTests
{
    [Theory]
    [InlineData(50_000, BudgetRolloverPolicy.Reset, 0)]
    [InlineData(50_000, BudgetRolloverPolicy.CarryPositive, 50_000)]
    [InlineData(50_000, BudgetRolloverPolicy.CarryNegative, 0)]
    [InlineData(50_000, BudgetRolloverPolicy.CarryBoth, 50_000)]
  [InlineData(-20_000, BudgetRolloverPolicy.Reset, 0)]
    [InlineData(-20_000, BudgetRolloverPolicy.CarryPositive, 0)]
    [InlineData(-20_000, BudgetRolloverPolicy.CarryNegative, -20_000)]
    [InlineData(-20_000, BudgetRolloverPolicy.CarryBoth, -20_000)]
    public void ComputeCarry_matches_adr_examples(decimal remaining, BudgetRolloverPolicy policy, decimal expected)
    {
        Assert.Equal(expected, BudgetRolloverCalculator.ComputeCarry(remaining, policy));
    }
}