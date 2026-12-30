using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>Builds investor cash flows from asset lots, disposals, and terminal market value (AST-10).</summary>
public static class InvestmentPortfolioCashFlowBuilder
{
    public sealed record Options(bool IncludeNonInvestmentKinds = false);

    public static IReadOnlyList<XirrCalculator.CashFlow> BuildForAssets(
        IReadOnlyList<Asset> assets,
        DateOnly asOfOn,
        Options? options = null)
    {
        ArgumentNullException.ThrowIfNull(assets);
        options ??= new Options();

        var flows = new List<XirrCalculator.CashFlow>();
        foreach (var asset in assets)
        {
            if (!options.IncludeNonInvestmentKinds && asset.Kind != AssetKind.Investment)
                continue;

            foreach (var lot in asset.Lots)
            {
                if (lot.AcquiredOn > asOfOn)
                    continue;

                var outflow = -(lot.Quantity * lot.UnitCost + lot.AcquisitionFees);
                if (outflow != 0m)
                    flows.Add(new XirrCalculator.CashFlow(lot.AcquiredOn, outflow));
            }

            foreach (var disposal in asset.Disposals)
            {
                if (disposal.DisposedOn > asOfOn)
                    continue;

                var inflow = disposal.NetProceeds();
                if (inflow != 0m)
                    flows.Add(new XirrCalculator.CashFlow(disposal.DisposedOn, inflow));
            }

            var remainingQty = asset.Lots.Sum(l => l.RemainingQuantity);
            if (remainingQty > 0m)
            {
                var valuation = AssetValuationAsOfSelector.Select(asset.Valuations, asOfOn);
                var terminal = valuation?.MarketValue;
                if (terminal is > 0m)
                    flows.Add(new XirrCalculator.CashFlow(asOfOn, terminal.Value));
            }
        }

        return flows;
    }
}