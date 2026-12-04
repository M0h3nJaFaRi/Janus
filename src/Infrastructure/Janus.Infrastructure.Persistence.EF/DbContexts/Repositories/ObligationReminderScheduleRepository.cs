using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ObligationReminderScheduleRepository(JanusDbContext dbContext) : IObligationReminderScheduleRepository
{
    private IQueryable<ObligationReminderSchedule> Query() => dbContext.ObligationReminderSchedules;

    public Task<ObligationReminderSchedule?> GetByObligationIdAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        Query().AsNoTracking()
            .Include("_stages")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.ObligationId == obligationId, cancellationToken);

    public Task<ObligationReminderSchedule?> GetByObligationIdForUpdateAsync(Guid ledgerId, Guid obligationId, CancellationToken cancellationToken = default) =>
        Query()
            .Include("_stages")
            .FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.ObligationId == obligationId, cancellationToken);

    public async Task<IReadOnlyList<ObligationReminderSchedule>> ListEnabledAsync(int take, CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 500);
        return await Query().AsNoTracking()
            .Where(s => s.IsEnabled)
            .Include("_stages")
            .OrderBy(s => s.LedgerId)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(ObligationReminderSchedule schedule, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(schedule);
        await dbContext.ObligationReminderSchedules.AddAsync(schedule, cancellationToken);
    }
}