using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Planning.Events;

public sealed record PlanningWishlistItemEditedEvent(Guid LedgerId, Guid ItemId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);