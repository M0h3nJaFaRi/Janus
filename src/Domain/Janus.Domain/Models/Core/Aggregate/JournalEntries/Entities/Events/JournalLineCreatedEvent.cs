using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities.Events;

/// <summary>
/// Raised when a line is added to a journal entry.
/// </summary>
public sealed record JournalLineCreatedEvent(
    Guid LedgerId,
    Guid JournalEntryId,
    Guid JournalLineId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);