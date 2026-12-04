using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;

/// <summary>Raised when an obligation reminder schedule is created.</summary>
public sealed record ObligationReminderScheduleCreatedEvent(
    Guid LedgerId,
    Guid ScheduleId,
    Guid ObligationId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);