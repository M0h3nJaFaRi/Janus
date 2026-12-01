using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Events;

/// <summary>
/// Raised when a journal entry is created (draft or reversal).
/// </summary>
public sealed record JournalEntryCreatedEvent(Guid LedgerId, Guid JournalEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);