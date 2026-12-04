using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Events;

/// <summary>Raised when asset metadata is updated.</summary>
public sealed record AssetEditedEvent(
    Guid LedgerId,
    Guid AssetId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);