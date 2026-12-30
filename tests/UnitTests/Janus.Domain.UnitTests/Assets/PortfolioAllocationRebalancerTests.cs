using Janus.Domain.Models.Core.Services.Assets;

namespace Janus.Domain.UnitTests.Assets;

public sealed class PortfolioAllocationRebalancerTests
{
    private static readonly Guid A = Guid.Parse("11111111-1111-4111-8111-111111111111");
    private static readonly Guid B = Guid.Parse("22222222-2222-4222-8222-222222222222");

    [Fact]
    public void Analyze_suggests_trades_to_target_weights()
    {
        var holdings = new[]
        {
            new PortfolioAllocationRebalancer.Holding(A, "Equity", 70_000m),
            new PortfolioAllocationRebalancer.Holding(B, "Bond", 30_000m),
        };
        var targets = new[]
        {
            new PortfolioAllocationRebalancer.TargetWeight(A, 50m),
            new PortfolioAllocationRebalancer.TargetWeight(B, 50m),
        };

        var result = PortfolioAllocationRebalancer.Analyze(holdings, targets, 1m);
        Assert.Equal(100_000m, result.TotalPortfolioValue);
        Assert.Equal(2, result.SuggestedTrades.Count);

        var tradeA = result.SuggestedTrades.Single(t => t.AssetId == A);
        Assert.Equal(-20_000m, tradeA.SignedAmount);
    }
}