using Janus.Domain.Models.Core.Aggregate.ObligationReminders;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;

/// <summary>Persistence port for materialized reminder triggers.</summary>
public interface IObligationReminderTriggerRepository
{
    Task<ObligationReminderTrigger?> GetByDedupKeyAsync(string dedupKey, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ObligationReminderTrigger>> ListPendingForScheduleAsync(Guid ledgerId, Guid scheduleId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ObligationReminderTrigger>> ListDueAsync(DateTimeOffset asOfUtc, int take, CancellationToken cancellationToken = default);

    Task AddAsync(ObligationReminderTrigger trigger, CancellationToken cancellationToken = default);
}