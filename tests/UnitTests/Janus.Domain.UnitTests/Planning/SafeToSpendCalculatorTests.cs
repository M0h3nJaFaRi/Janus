using Janus.Domain.Models.Core.Services.Planning;

namespace Janus.Domain.UnitTests.Planning;

public sealed class SafeToSpendCalculatorTests
{
    [Fact]
    public void Compute_divides_available_by_days()
    {
        var input = new SafeToSpendCalculator.Input(
            LiquidBalance: 1_000_000m,
            ObligationsDueBeforeNextIncome: 200_000m,
            MandatoryBudgetRemaining: 100_000m,
            DaysUntilNextIncome: 10);

        var result = SafeToSpendCalculator.Compute(input);

        Assert.Equal(700_000m, result.TotalAvailable);
        Assert.Equal(70_000m, result.DailyAllowance);
    }
}