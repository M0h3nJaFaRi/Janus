using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when a reminder trigger changes status.</summary>
public sealed record ObligationReminderTriggerEditedEvent(
    Guid LedgerId,
    Guid TriggerId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);