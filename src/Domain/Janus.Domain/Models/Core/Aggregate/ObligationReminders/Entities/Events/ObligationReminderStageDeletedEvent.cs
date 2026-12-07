using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities.Events;

/// <summary>Raised when a reminder stage row is soft-deleted.</summary>
public sealed record ObligationReminderStageDeletedEvent(
    Guid LedgerId,
    Guid ScheduleId,
    Guid StageId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);