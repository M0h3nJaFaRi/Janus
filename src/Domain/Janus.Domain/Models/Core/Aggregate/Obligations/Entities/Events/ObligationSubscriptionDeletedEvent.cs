using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when subscription details are soft-deleted.</summary>
public sealed record ObligationSubscriptionDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);