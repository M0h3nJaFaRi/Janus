using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when an occurrence is removed.</summary>
public sealed record LedgerRecurringOccurrenceDeletedEvent(
    Guid LedgerId,
    Guid OccurrenceId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);