using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when promissory-note details are created on an obligation.</summary>
public sealed record ObligationPromissoryNoteCreatedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly DueOn,
    decimal Amount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);