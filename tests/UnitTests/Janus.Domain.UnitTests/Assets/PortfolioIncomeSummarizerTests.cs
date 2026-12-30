using Janus.Domain.Models.Core.Services.Assets;

namespace Janus.Domain.UnitTests.Assets;

public sealed class PortfolioIncomeSummarizerTests
{
    [Fact]
    public void Summarize_groups_deposit_and_dividend_totals()
    {
        var deposits = new[]
        {
            new PortfolioIncomeSummarizer.DepositInterestLine(
                Guid.CreateVersion7(), "Deposit", new DateOnly(2025, 3, 31), 120m, "IRR"),
        };
        var dividends = new[]
        {
            new PortfolioIncomeSummarizer.DividendLine(Guid.CreateVersion7(), "Dividend", new DateOnly(2025, 4, 1), 80m, "IRR"),
        };

        var result = PortfolioIncomeSummarizer.Summarize(
            new DateOnly(2025, 1, 1),
            new DateOnly(2025, 12, 31),
            deposits,
            dividends);

        Assert.Equal(2, result.TotalsByCurrency.Count);
        Assert.Contains(result.TotalsByCurrency, t => t.IncomeType == "deposit_interest" && t.Amount == 120m);
        Assert.Contains(result.TotalsByCurrency, t => t.IncomeType == "dividends" && t.Amount == 80m);
    }
}