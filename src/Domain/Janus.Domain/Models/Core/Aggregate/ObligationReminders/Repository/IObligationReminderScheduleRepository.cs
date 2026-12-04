using Janus.Domain.Models.Core.Aggregate.ObligationReminders;

namespace Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;

/// <summary>Persistence port for obligation reminder schedules.</summary>
public interface IObligationReminderScheduleRepository
{
    Task<ObligationReminderSchedule?> GetByObligationIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<ObligationReminderSchedule?> GetByObligationIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ObligationReminderSchedule>> ListEnabledAsync(int take, CancellationToken cancellationToken = default);

    Task AddAsync(ObligationReminderSchedule schedule, CancellationToken cancellationToken = default);
}