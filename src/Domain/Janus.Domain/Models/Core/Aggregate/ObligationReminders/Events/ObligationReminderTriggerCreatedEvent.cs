using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when a reminder trigger row is materialized.</summary>
public sealed record ObligationReminderTriggerCreatedEvent(
    Guid LedgerId,
    Guid TriggerId,
    Guid ScheduleId,
    string DedupKey,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);