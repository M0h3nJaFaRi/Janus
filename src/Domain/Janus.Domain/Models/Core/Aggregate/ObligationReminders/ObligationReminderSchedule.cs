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
            .SetLedgerId(ledgerId)
            .SetObligationId(obligationId)
            .SetIsEnabled(isEnabled);

        schedule.ReplaceStagesInternal(stages, createdBy);
        schedule.RaiseDomainEvent(new ObligationReminderScheduleCreatedEvent(ledgerId, id, obligationId, at));
        return schedule;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(ObligationReminderSchedule input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetIsEnabled(input.IsEnabled);
        if (StagesDiffer(input.Stages))
        {
            var tuples = input.Stages
                .Select(s => (s.DaysBeforeDue, s.Channel, (TimeOnly?)s.LocalFireTime))
                .ToArray();
            ReplaceStagesInternal(tuples, modifiedBy, softDeleteRemoved: true);
        }

        Touch(modifiedBy);
        RaiseDomainEvent(new ObligationReminderScheduleEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Replaces all stages and toggles enabled flag.</summary>
    public void ReplaceStages(
        IReadOnlyList<(int DaysBeforeDue, NotificationChannel Channel, TimeOnly? LocalFireTime)> stages,
        bool isEnabled,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var incoming = Create(Id, LedgerId, ObligationId, stages, isEnabled, modifiedBy, occurredAtUtc);
        Update(incoming, modifiedBy, occurredAtUtc);
    }

    /// <summary>Soft-deletes the schedule and stages.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        foreach (var stage in _stages)
            stage.Delete(deletedBy, at);

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new ObligationReminderScheduleDeletedEvent(LedgerId, Id, at));
    }

    private void ReplaceStagesInternal(
        IReadOnlyList<(int DaysBeforeDue, NotificationChannel Channel, TimeOnly? LocalFireTime)> stages,
        ulong? createdBy = null,
        bool softDeleteRemoved = false)
    {
        if (stages is null || stages.Count == 0)
            throw new ArgumentException("At least one reminder stage is required.", nameof(stages));

        if (stages.Count > MaxStages)
            throw new ArgumentOutOfRangeException(nameof(stages));

        if (softDeleteRemoved)
        {
            foreach (var existing in _stages.ToArray())
                existing.Delete(createdBy);
            _stages.Clear();
        }
        else
        {
            _stages.Clear();
        }

        foreach (var (daysBeforeDue, channel, localFireTime) in stages.OrderByDescending(s => s.DaysBeforeDue))
        {
            var stage = ObligationReminderStage.Create(
                Guid.CreateVersion7(),
                LedgerId,
                Id,
                daysBeforeDue,
                channel,
                localFireTime ?? ReminderFireTimeCalculator.DefaultLocalFireTime,
                createdBy);
            _stages.Add(stage);
        }
    }

    internal ObligationReminderSchedule SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal ObligationReminderSchedule SetObligationId(Guid obligationId)
    {
        ObligationId = obligationId;
        return this;
    }

    internal ObligationReminderSchedule SetIsEnabled(bool isEnabled)
    {
        IsEnabled = isEnabled;
        return this;
    }

    internal bool HasChanges(ObligationReminderSchedule input) =>
        IsEnabled != input.IsEnabled || StagesDiffer(input.Stages);

    private bool StagesDiffer(IReadOnlyList<ObligationReminderStage> other)
    {
        if (_stages.Count != other.Count)
            return true;

        var left = _stages.OrderByDescending(s => s.DaysBeforeDue).ThenBy(s => s.Channel).ToArray();
        var right = other.OrderByDescending(s => s.DaysBeforeDue).ThenBy(s => s.Channel).ToArray();
        for (var i = 0; i < left.Length; i++)
        {
            if (left[i].DaysBeforeDue != right[i].DaysBeforeDue
                || left[i].Channel != right[i].Channel
                || left[i].LocalFireTime != right[i].LocalFireTime)
                return true;
        }

        return false;
    }

    private ObligationReminderSchedule(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _stages = new DomainCollection<ObligationReminderStage>();
    }
}