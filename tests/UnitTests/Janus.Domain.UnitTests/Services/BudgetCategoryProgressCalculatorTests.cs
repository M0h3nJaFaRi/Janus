using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class BudgetCategoryProgressCalculatorTests
{
    [Theory]
    [InlineData(100_000, 20_000, 30_000, 120_000, 30_000, 90_000, 25, false)]
    [InlineData(50_000, 0, 60_000, 50_000, 60_000, -10_000, 120, true)]
    public void ComputeCategoryProgress_matches_ceiling_and_activity(
        decimal planned,
        decimal carry,
        decimal activity,
        decimal expectedCeiling,
        decimal expectedActivity,
        decimal expectedRemaining,
        int? expectedPercentWhole,
        bool expectedOver)
    {
        var result = BudgetCategoryProgressCalculator.ComputeCategoryProgress(planned, carry, activity);

        Assert.Equal(expectedCeiling, result.EffectiveCeiling);
        Assert.Equal(expectedActivity, result.ActivityAmount);
        Assert.Equal(expectedRemaining, result.Remaining);
        Assert.Equal(expectedOver, result.IsOverCap);

        if (expectedPercentWhole is null)
            Assert.Null(result.ProgressPercent);
        else
            Assert.Equal(expectedPercentWhole, result.ProgressPercent);
    }

    [Fact]
    public void DefaultCapWarningThresholds_are_80_90_100()
    {
        Assert.Equal([80m, 90m, 100m], BudgetCategoryProgressCalculator.DefaultCapWarningThresholdPercents);
    }

    [Fact]
    public void ComputeEnvelopeProgress_when_under_assigned()
    {
        var result = BudgetCategoryProgressCalculator.ComputeEnvelopeProgress(200_000, 50_000);

        Assert.Equal(150_000, result.Available);
        Assert.Equal(25m, result.ProgressPercent);
        Assert.False(result.IsOverAssigned);
    }
}