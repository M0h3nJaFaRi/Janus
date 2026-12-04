using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

/// <summary>Raised when an acquisition lot is added.</summary>
public sealed record AssetLotCreatedEvent(
    Guid LedgerId,
    Guid AssetId,
    Guid LotId,
    int SequenceNumber,
    decimal Quantity,
    DateOnly AcquiredOn,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);