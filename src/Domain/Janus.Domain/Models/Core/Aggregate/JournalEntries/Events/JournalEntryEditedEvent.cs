using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Events;

/// <summary>
/// Raised when a draft entry is edited or transitions to posted.
/// </summary>
public sealed record JournalEntryEditedEvent(Guid LedgerId, Guid JournalEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);