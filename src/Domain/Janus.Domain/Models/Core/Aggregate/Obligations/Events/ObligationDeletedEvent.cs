using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Events;

/// <summary>Raised when an obligation is soft-deleted.</summary>
public sealed record ObligationDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);