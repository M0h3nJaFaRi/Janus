using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities.Events;

/// <summary>
/// Raised when a draft journal line changes (not used for posted immutability).
/// </summary>
public sealed record JournalLineEditedEvent(
    Guid LedgerId,
    Guid JournalEntryId,
    Guid JournalLineId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);