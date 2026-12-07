using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Enums;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders;

/// <summary>Materialized reminder firing for one stage and due anchor (idempotent by dedup key).</summary>
public sealed class ObligationReminderTrigger : AggregateRoot<Guid>, ILedgerScoped
{
    private ObligationReminderTrigger() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent schedule.</summary>
    public Guid ScheduleId { get; private set; }

    /// <summary>Parent obligation.</summary>
    public Guid ObligationId { get; private set; }

    /// <summary>Stage that produced this trigger.</summary>
    public Guid StageId { get; private set; }

    /// <summary>Installment id or obligation id for single-anchor kinds.</summary>
    public Guid DueAnchorId { get; private set; }

    /// <summary>Civil due date of the anchor.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Offset days before <see cref="DueOn"/>.</summary>
    public int DaysBeforeDue { get; private set; }

    /// <summary>Channel to deliver.</summary>
    public NotificationChannel Channel { get; private set; }

    /// <summary>UTC instant when this trigger becomes eligible.</summary>
    public DateTimeOffset FireAtUtc { get; private set; }

    /// <summary>Stable deduplication key.</summary>
    public string DedupKey { get; private set; } = null!;

    /// <summary>Dispatch status.</summary>
    public ObligationReminderTriggerStatus Status { get; private set; }

    /// <summary>Linked notification outbox row when enqueued.</summary>
    public Guid? NotificationOutboxId { get; private set; }

    /// <summary>Creates a pending trigger row.</summary>
    public static ObligationReminderTrigger CreatePending(
        Guid id,
        Guid ledgerId,
        Guid scheduleId,
        Guid obligationId,
        Guid stageId,
        Guid dueAnchorId,
        DateOnly dueOn,
        int daysBeforeDue,
        NotificationChannel channel,
        DateTimeOffset fireAtUtc,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var dedup = ReminderFireTimeCalculator.BuildDedupKey(obligationId, dueAnchorId, daysBeforeDue, dueOn, channel);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var trigger = new ObligationReminderTrigger(id, createdBy)
        {
            LedgerId = ledgerId,
            ScheduleId = scheduleId,
            ObligationId = obligationId,
            StageId = stageId,
            DueAnchorId = dueAnchorId,
            DueOn = dueOn,
            DaysBeforeDue = daysBeforeDue,
            Channel = channel,
            FireAtUtc = fireAtUtc,
            DedupKey = dedup,
            Status = ObligationReminderTriggerStatus.Pending,
        };

        trigger.RaiseDomainEvent(new ObligationReminderTriggerCreatedEvent(ledgerId, id, scheduleId, dedup, at));
        return trigger;
    }

    /// <summary>Marks the trigger enqueued with an outbox identifier.</summary>
    public void MarkEnqueued(Guid notificationOutboxId, DateTimeOffset occurredAtUtc = default)
    {
        if (Status != ObligationReminderTriggerStatus.Pending)
            throw new InvalidOperationException("Only pending triggers can be enqueued.");

        Status = ObligationReminderTriggerStatus.Enqueued;
        NotificationOutboxId = notificationOutboxId;
        RaiseDomainEvent(new ObligationReminderTriggerEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks a pending trigger superseded during refresh.</summary>
    public void MarkSuperseded(DateTimeOffset occurredAtUtc = default)
    {
        if (Status == ObligationReminderTriggerStatus.Enqueued)
            throw new InvalidOperationException("Enqueued triggers cannot be superseded.");

        Status = ObligationReminderTriggerStatus.Superseded;
        RaiseDomainEvent(new ObligationReminderTriggerEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Marks a pending trigger cancelled.</summary>
    public void MarkCancelled(DateTimeOffset occurredAtUtc = default)
    {
        if (Status == ObligationReminderTriggerStatus.Enqueued)
            throw new InvalidOperationException("Enqueued triggers cannot be cancelled.");

        Status = ObligationReminderTriggerStatus.Cancelled;
        RaiseDomainEvent(new ObligationReminderTriggerEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the trigger row.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ObligationReminderTriggerDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private ObligationReminderTrigger(Guid id, ulong? createdBy) : base(id, createdBy) { }
}