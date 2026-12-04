using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Events;

/// <summary>Raised when an obligation header mutates.</summary>
public sealed record ObligationEditedEvent(Guid LedgerId, Guid ObligationId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);