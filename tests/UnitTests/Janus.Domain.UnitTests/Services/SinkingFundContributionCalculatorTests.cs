using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class SinkingFundContributionCalculatorTests
{
    [Fact]
    public void SuggestMonthlyContribution_divides_remaining_by_months()
    {
        var monthly = SinkingFundContributionCalculator.SuggestMonthlyContribution(
            targetAmount: 12_000_000m,
            savedAmount: 2_000_000m,
            today: new DateOnly(2026, 1, 1),
            targetDate: new DateOnly(2026, 5, 1));

        Assert.Equal(2_000_000m, monthly);
    }

    [Fact]
    public void SuggestMonthlyContribution_returns_zero_when_funded()
    {
        var monthly = SinkingFundContributionCalculator.SuggestMonthlyContribution(
            1_000_000m,
            1_000_000m,
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 12, 1));

        Assert.Equal(0m, monthly);
    }
}