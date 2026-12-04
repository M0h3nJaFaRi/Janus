using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when an obligation reminder schedule is updated.</summary>
public sealed record ObligationReminderScheduleEditedEvent(
    Guid LedgerId,
    Guid ScheduleId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);