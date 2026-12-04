using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Enums;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;
using Janus.Domain.Models.Core.Aggregate.Obligations;
using Janus.Domain.Models.Core.Services;
using Framework.Time;

namespace Janus.Application.Obligations;

/// <summary>Materializes and reconciles reminder triggers for one schedule.</summary>
internal static class ObligationReminderTriggerRefresh
{
    public static async Task<(int Created, int Superseded)> RefreshAsync(
        ObligationReminderSchedule schedule,
        Obligation obligation,
        IObligationReminderTriggerRepository triggers,
        ISystemClock clock,
        CancellationToken cancellationToken)
    {
        var pending = await triggers.ListPendingForScheduleAsync(schedule.LedgerId, schedule.Id, cancellationToken).ConfigureAwait(false);
        var superseded = 0;

        if (!schedule.IsEnabled)
        {
            foreach (var row in pending)
            {
                row.MarkCancelled(clock.UtcNow);
                superseded++;
            }

            return (0, superseded);
        }

        var anchors = ObligationDueAnchorResolver.Resolve(obligation);
        var desiredKeys = new HashSet<string>(StringComparer.Ordinal);

        var created = 0;
        foreach (var anchor in anchors)
        {
            foreach (var stage in schedule.Stages)
            {
                var fireAt = ReminderFireTimeCalculator.ComputeFireAtUtc(anchor.DueOn, stage.DaysBeforeDue, stage.LocalFireTime);
                var dedup = ReminderFireTimeCalculator.BuildDedupKey(
                    schedule.ObligationId,
                    anchor.AnchorId,
                    stage.DaysBeforeDue,
                    anchor.DueOn,
                    stage.Channel);
                desiredKeys.Add(dedup);

                var existing = await triggers.GetByDedupKeyAsync(dedup, cancellationToken).ConfigureAwait(false);
                if (existing is not null)
                    continue;

                var trigger = ObligationReminderTrigger.CreatePending(
                    Guid.CreateVersion7(),
                    schedule.LedgerId,
                    schedule.Id,
                    schedule.ObligationId,
                    stage.Id,
                    anchor.AnchorId,
                    anchor.DueOn,
                    stage.DaysBeforeDue,
                    stage.Channel,
                    fireAt,
                    schedule.CreatedBy,
                    clock.UtcNow);

                await triggers.AddAsync(trigger, cancellationToken).ConfigureAwait(false);
                created++;
            }
        }

        foreach (var row in pending)
        {
            if (desiredKeys.Contains(row.DedupKey))
                continue;

            row.MarkSuperseded(clock.UtcNow);
            superseded++;
        }

        return (created, superseded);
    }
}