using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when subscription details are created.</summary>
public sealed record ObligationSubscriptionCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly DueOn,
    decimal Amount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);