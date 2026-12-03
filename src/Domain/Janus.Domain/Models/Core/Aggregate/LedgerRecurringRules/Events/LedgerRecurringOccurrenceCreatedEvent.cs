using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Events;

/// <summary>Raised when a pending occurrence is scheduled.</summary>
public sealed record LedgerRecurringOccurrenceCreatedEvent(
    Guid LedgerId,
    Guid OccurrenceId,
    Guid RuleId,
    DateOnly ScheduledOn,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);