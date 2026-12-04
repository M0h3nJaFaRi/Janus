using Janus.Application.Contracts.Assets;
using Janus.Application.Contracts.Assets.DisposeAsset;
using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Assets;

internal static class AssetMapping
{
    public static AssetKind ToDomain(this AssetKindApi kind) => kind switch
    {
        AssetKindApi.Generic => AssetKind.Generic,
        AssetKindApi.Investment => AssetKind.Investment,
        AssetKindApi.Property => AssetKind.Property,
        AssetKindApi.Deposit => AssetKind.Deposit,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    public static AssetKindApi ToApi(this AssetKind kind) => kind switch
    {
        AssetKind.Generic => AssetKindApi.Generic,
        AssetKind.Investment => AssetKindApi.Investment,
        AssetKind.Property => AssetKindApi.Property,
        AssetKind.Deposit => AssetKindApi.Deposit,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null),
    };

    public static AssetDto ToDto(this Asset asset, DateOnly? asOf = null)
    {
        var asOfDate = asOf ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var cost = AssetCostBasisCalculator.RemainingCostBasis(asset.Lots);
        var valuation = AssetValuationAsOfSelector.Select(asset.Valuations, asOfDate);
        var market = valuation?.MarketValue;
        var realized = asset.TotalRealizedGainLoss();
        var pl = AssetProfitLossCalculator.Compute(cost, market, realized);
        var plDto = new AssetProfitLossDto(pl.CostBasis, pl.MarketValue, pl.UnrealizedGainLoss, pl.RealizedGainLoss);

        return new AssetDto(
            asset.Id,
            asset.LedgerId,
            asset.Name,
            asset.Memo,
            asset.Kind.ToApi(),
            asset.AssetAccountId,
            asset.CurrencyCode,
            asset.Lots.OrderBy(l => l.SequenceNumber).Select(l => l.ToDto()).ToArray(),
            asset.Valuations.OrderByDescending(v => v.EffectiveOn).ThenByDescending(v => v.CreatedAt).Select(v => v.ToDto()).ToArray(),
            asset.Disposals.OrderBy(d => d.DisposedOn).ThenBy(d => d.CreatedAt).Select(d => d.ToDto()).ToArray(),
            valuation is null ? null : plDto);
    }

    public static AssetDisposalDto ToDto(this AssetDisposal disposal) =>
        new(
            disposal.Id,
            disposal.DisposedOn,
            disposal.Quantity,
            disposal.GrossProceeds,
            disposal.DisposalFees,
            disposal.NetProceeds(),
            disposal.TotalRealizedGainLoss,
            disposal.CurrencyCode,
            disposal.Allocations.Select(a => a.ToDto()).ToArray());

    private static AssetDisposalLotAllocationDto ToDto(this AssetDisposalLotAllocation row) =>
        new(row.Id, row.LotId, row.Quantity, row.AllocatedCostBasis, row.AllocatedProceeds, row.RealizedGainLoss, row.CurrencyCode);

    private static AssetLotDto ToDto(this AssetLot lot) =>
        new(lot.Id, lot.SequenceNumber, lot.Quantity, lot.RemainingQuantity, lot.UnitCost, lot.AcquisitionFees, lot.CurrencyCode, lot.AcquiredOn);

    private static AssetValuationDto ToDto(this AssetValuation row) =>
        new(row.Id, row.EffectiveOn, row.MarketValue, row.CurrencyCode, row.Memo);
}