using Janus.Domain.Models.Core.Services;

namespace Janus.Application.UnitTests.Budgeting;

public sealed class BudgetCategoryProgressCalculatorApplicationTests
{
    [Fact]
    public void Progress_percent_at_cap_is_100()
    {
        var result = BudgetCategoryProgressCalculator.ComputeCategoryProgress(100_000, 0, 100_000);
        Assert.Equal(100m, result.ProgressPercent);
        Assert.False(result.IsOverCap);
    }
}