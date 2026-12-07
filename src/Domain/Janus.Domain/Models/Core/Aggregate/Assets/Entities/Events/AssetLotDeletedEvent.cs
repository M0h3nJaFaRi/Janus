using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when an asset lot is soft-deleted.</summary>
public sealed record AssetLotDeletedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid LotId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);