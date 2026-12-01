using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Events;

/// <summary>
/// Raised when a draft entry is soft-deleted.
/// </summary>
public sealed record JournalEntryDeletedEvent(Guid LedgerId, Guid JournalEntryId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);