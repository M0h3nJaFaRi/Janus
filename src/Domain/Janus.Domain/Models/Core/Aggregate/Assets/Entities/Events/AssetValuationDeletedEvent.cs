using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when an asset valuation row is soft-deleted.</summary>
public sealed record AssetValuationDeletedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid ValuationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);