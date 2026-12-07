using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when an obligation reminder schedule is soft-deleted.</summary>
public sealed record ObligationReminderScheduleDeletedEvent(
    Guid LedgerId,
    Guid ScheduleId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);