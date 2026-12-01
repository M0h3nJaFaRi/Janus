using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities.Events;

/// <summary>
/// Raised when a draft journal line is removed before posting.
/// </summary>
public sealed record JournalLineDeletedEvent(
    Guid LedgerId,
    Guid JournalEntryId,
    Guid JournalLineId,
    DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);