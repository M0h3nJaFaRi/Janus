using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when an occurrence is edited, posted, or skipped.</summary>
public sealed record LedgerRecurringOccurrenceEditedEvent(
    Guid LedgerId,
    Guid OccurrenceId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);