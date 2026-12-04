using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when an append-only valuation row is recorded.</summary>
public sealed record AssetValuationRecordedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid ValuationId,
    DateOnly EffectiveOn,
    decimal MarketValue,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);