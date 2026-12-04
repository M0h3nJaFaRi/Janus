using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Events;

/// <summary>Raised when an asset is soft-deleted.</summary>
public sealed record AssetDeletedEvent(
    Guid LedgerId,
    Guid AssetId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);