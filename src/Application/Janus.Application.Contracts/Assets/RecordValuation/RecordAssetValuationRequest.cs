namespace Janus.Application.Contracts.Assets.RecordValuation;

public sealed record RecordAssetValuationRequest(
    DateOnly EffectiveOn,
    decimal MarketValue,
    string? Memo);