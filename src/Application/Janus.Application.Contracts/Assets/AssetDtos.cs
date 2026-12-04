namespace Janus.Application.Contracts.Assets;

public sealed record AssetLotDto(
    Guid Id,
    int SequenceNumber,
    decimal Quantity,
    decimal RemainingQuantity,
    decimal UnitCost,
    decimal AcquisitionFees,
    string CurrencyCode,
    DateOnly AcquiredOn);

public sealed record AssetValuationDto(
    Guid Id,
    DateOnly EffectiveOn,
    decimal MarketValue,
    string CurrencyCode,
    string? Memo);

public sealed record AssetProfitLossDto(
    decimal CostBasis,
    decimal? MarketValue,
    decimal? UnrealizedGainLoss,
    decimal RealizedGainLoss);

public sealed record AssetDisposalLotAllocationDto(
    Guid Id,
    Guid LotId,
    decimal Quantity,
    decimal AllocatedCostBasis,
    decimal AllocatedProceeds,
    decimal RealizedGainLoss,
    string CurrencyCode);

public sealed record AssetDisposalDto(
    Guid Id,
    DateOnly DisposedOn,
    decimal Quantity,
    decimal GrossProceeds,
    decimal DisposalFees,
    decimal NetProceeds,
    decimal TotalRealizedGainLoss,
    string CurrencyCode,
    IReadOnlyList<AssetDisposalLotAllocationDto> Allocations);

public sealed record AssetDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string? Memo,
    AssetKindApi Kind,
    ulong AssetAccountId,
    string CurrencyCode,
    IReadOnlyList<AssetLotDto> Lots,
    IReadOnlyList<AssetValuationDto> Valuations,
    IReadOnlyList<AssetDisposalDto> Disposals,
    AssetProfitLossDto? ProfitLossAsOf,
    AssetDepreciationScheduleDto? DepreciationSchedule,
    AssetDepositInterestPlanDto? DepositInterestPlan,
    AssetPreciousMetalProfileDto? PreciousMetalProfile);