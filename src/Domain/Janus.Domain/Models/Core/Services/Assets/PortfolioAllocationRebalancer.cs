namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>AST-11 target allocation drift and suggested rebalance trades.</summary>
public static class PortfolioAllocationRebalancer
{
    public sealed record Holding(Guid AssetId, string Name, decimal MarketValueFunctional);

    public sealed record TargetWeight(Guid AssetId, decimal TargetPercent);

    public sealed record DriftLine(
        Guid AssetId,
        string Name,
        decimal CurrentPercent,
        decimal TargetPercent,
        decimal DriftPercent,
        decimal CurrentValue,
        decimal TargetValue,
        decimal TradeAmountToTarget);

    public sealed record Result(
        decimal TotalPortfolioValue,
        IReadOnlyList<DriftLine> Lines,
        decimal MaxAbsoluteDriftPercent,
        IReadOnlyList<SuggestedTrade> SuggestedTrades,
        decimal MinimumTradeThreshold);

    public sealed record SuggestedTrade(Guid AssetId, string Name, decimal SignedAmount, string Rationale);

    public static Result Analyze(
        IReadOnlyList<Holding> holdings,
        IReadOnlyList<TargetWeight> targets,
        decimal minimumTradeThreshold = 1m)
    {
        ArgumentNullException.ThrowIfNull(holdings);
        ArgumentNullException.ThrowIfNull(targets);

        var targetSum = targets.Sum(t => t.TargetPercent);
        if (Math.Abs(targetSum - 100m) > 0.01m)
            throw new ArgumentException("Target weights must sum to 100.", nameof(targets));

        var total = holdings.Sum(h => h.MarketValueFunctional);
        if (total <= 0m)
        {
            return new Result(0m, [], 0m, [], minimumTradeThreshold);
        }

        var targetByAsset = targets.ToDictionary(t => t.AssetId, t => t.TargetPercent);
        var lines = new List<DriftLine>();
        foreach (var holding in holdings.OrderBy(h => h.Name, StringComparer.OrdinalIgnoreCase))
        {
            targetByAsset.TryGetValue(holding.AssetId, out var targetPct);
            var currentPct = holding.MarketValueFunctional / total * 100m;
            var targetValue = total * targetPct / 100m;
            var trade = targetValue - holding.MarketValueFunctional;
            lines.Add(new DriftLine(
                holding.AssetId,
                holding.Name,
                Math.Round(currentPct, 4, MidpointRounding.ToEven),
                targetPct,
                Math.Round(currentPct - targetPct, 4, MidpointRounding.ToEven),
                holding.MarketValueFunctional,
                Math.Round(targetValue, 4, MidpointRounding.ToEven),
                Math.Round(trade, 4, MidpointRounding.ToEven)));
        }

        var maxDrift = lines.Count == 0 ? 0m : lines.Max(l => Math.Abs(l.DriftPercent));
        var trades = lines
            .Where(l => Math.Abs(l.TradeAmountToTarget) >= minimumTradeThreshold)
            .Select(l => new SuggestedTrade(
                l.AssetId,
                l.Name,
                l.TradeAmountToTarget,
                l.TradeAmountToTarget > 0m
                    ? $"Increase allocation by {l.TradeAmountToTarget:N2} to reach {l.TargetPercent:N2}%."
                    : $"Reduce allocation by {Math.Abs(l.TradeAmountToTarget):N2} to reach {l.TargetPercent:N2}%."))
            .OrderByDescending(t => Math.Abs(t.SignedAmount))
            .ToList();

        return new Result(total, lines, maxDrift, trades, minimumTradeThreshold);
    }
}