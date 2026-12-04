using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Entities;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Events;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders;

/// <summary>Multi-stage reminder configuration for one obligation (OBL-10).</summary>
public sealed class ObligationReminderSchedule : AggregateRoot<Guid>, ILedgerScoped
{
    public const int MaxStages = 12;

    private readonly DomainCollection<ObligationReminderStage> _stages;

    private ObligationReminderSchedule()
    {
        _stages = new DomainCollection<ObligationReminderStage>();
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Target obligation.</summary>
    public Guid ObligationId { get; private set; }

    /// <summary>When false, triggers are not materialized.</summary>
    public bool IsEnabled { get; private set; }

    /// <summary>Configured stages ordered by offset.</summary>
    public IReadOnlyList<ObligationReminderStage> Stages => _stages;

    /// <summary>Creates a schedule with the initial stage set.</summary>
    public static ObligationReminderSchedule Create(
        Guid id,
        Guid ledgerId,
        Guid obligationId,
        IReadOnlyList<(int DaysBeforeDue, NotificationChannel Channel, TimeOnly? LocalFireTime)> stages,
        bool isEnabled = true,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var schedule = new ObligationReminderSchedule(id, createdBy)
        {
            LedgerId = ledgerId,
            ObligationId = obligationId,
            IsEnabled = isEnabled,
        };

        schedule.ReplaceStagesInternal(stages);
        schedule.RaiseDomainEvent(new ObligationReminderScheduleCreatedEvent(ledgerId, id, obligationId, at));
        return schedule;
    }

    /// <summary>Replaces all stages and toggles enabled flag.</summary>
    public void ReplaceStages(
        IReadOnlyList<(int DaysBeforeDue, NotificationChannel Channel, TimeOnly? LocalFireTime)> stages,
        bool isEnabled,
        DateTimeOffset occurredAtUtc = default)
    {
        IsEnabled = isEnabled;
        ReplaceStagesInternal(stages);
        RaiseDomainEvent(new ObligationReminderScheduleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private void ReplaceStagesInternal(IReadOnlyList<(int DaysBeforeDue, NotificationChannel Channel, TimeOnly? LocalFireTime)> stages)
    {
        if (stages is null || stages.Count == 0)
            throw new ArgumentException("At least one reminder stage is required.", nameof(stages));

        if (stages.Count > MaxStages)
            throw new ArgumentOutOfRangeException(nameof(stages));

        _stages.Clear();
        foreach (var (daysBeforeDue, channel, localFireTime) in stages.OrderByDescending(s => s.DaysBeforeDue))
        {
            var stage = ObligationReminderStage.Create(
                Guid.CreateVersion7(),
                LedgerId,
                Id,
                daysBeforeDue,
                channel,
                localFireTime ?? ReminderFireTimeCalculator.DefaultLocalFireTime,
                CreatedBy);
            _stages.Add(stage);
        }
    }

    private ObligationReminderSchedule(Guid id, ulong? createdBy) : base(id, createdBy) { }
}