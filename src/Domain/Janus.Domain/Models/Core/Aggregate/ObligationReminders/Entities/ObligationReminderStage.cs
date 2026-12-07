using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities;

/// <summary>One offset/channel pair on an obligation reminder schedule (OBL-10).</summary>
public sealed class ObligationReminderStage : Entity<Guid>, ILedgerScoped
{
    private ObligationReminderStage() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent schedule identifier.</summary>
    public Guid ScheduleId { get; private set; }

    /// <summary>Days before the due anchor when this stage fires.</summary>
    public int DaysBeforeDue { get; private set; }

    /// <summary>Delivery channel for this stage.</summary>
    public NotificationChannel Channel { get; private set; }

    /// <summary>Local fire time on the reminder civil day (Asia/Tehran).</summary>
    public TimeOnly LocalFireTime { get; private set; }

    /// <summary>Creates a reminder stage row.</summary>
    public static ObligationReminderStage Create(
        Guid id,
        Guid ledgerId,
        Guid scheduleId,
        int daysBeforeDue,
        NotificationChannel channel,
        TimeOnly localFireTime,
        ulong? createdBy = null)
    {
        if (daysBeforeDue < 0)
            throw new ArgumentOutOfRangeException(nameof(daysBeforeDue));

        return new ObligationReminderStage(id, createdBy)
        {
            LedgerId = ledgerId,
            ScheduleId = scheduleId,
            DaysBeforeDue = daysBeforeDue,
            Channel = channel,
            LocalFireTime = localFireTime,
        };
    }

    /// <summary>Soft-deletes the stage row.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        _ = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
    }

    private ObligationReminderStage(Guid id, ulong? createdBy) : base(id, createdBy) { }
}