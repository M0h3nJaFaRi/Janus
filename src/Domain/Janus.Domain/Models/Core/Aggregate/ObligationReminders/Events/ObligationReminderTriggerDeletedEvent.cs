using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when a reminder trigger row is soft-deleted.</summary>
public sealed record ObligationReminderTriggerDeletedEvent(
    Guid LedgerId,
    Guid TriggerId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);