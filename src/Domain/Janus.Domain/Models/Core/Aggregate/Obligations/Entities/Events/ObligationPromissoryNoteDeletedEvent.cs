using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;

/// <summary>Raised when promissory-note details are soft-deleted.</summary>
public sealed record ObligationPromissoryNoteDeletedEvent(
    Guid LedgerId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);