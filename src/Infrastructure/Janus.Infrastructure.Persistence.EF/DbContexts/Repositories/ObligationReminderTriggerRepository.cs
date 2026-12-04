using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Enums;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ObligationReminderTriggerRepository(JanusDbContext dbContext) : IObligationReminderTriggerRepository
{
    public Task<ObligationReminderTrigger?> GetByDedupKeyAsync(string dedupKey, CancellationToken cancellationToken = default) =>
        dbContext.ObligationReminderTriggers.AsNoTracking()
            .FirstOrDefaultAsync(t => t.DedupKey == dedupKey, cancellationToken);

    public async Task<IReadOnlyList<ObligationReminderTrigger>> ListPendingForScheduleAsync(
        Guid ledgerId,
        Guid scheduleId,
        CancellationToken cancellationToken = default) =>
        await dbContext.ObligationReminderTriggers
            .Where(t => t.LedgerId == ledgerId && t.ScheduleId == scheduleId && t.Status == ObligationReminderTriggerStatus.Pending)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<ObligationReminderTrigger>> ListDueAsync(DateTimeOffset asOfUtc, int take, CancellationToken cancellationToken = default)
    {
        var size = Math.Clamp(take, 1, 500);
        return await dbContext.ObligationReminderTriggers
            .Where(t => t.Status == ObligationReminderTriggerStatus.Pending && t.FireAtUtc <= asOfUtc)
            .OrderBy(t => t.FireAtUtc)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(ObligationReminderTrigger trigger, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(trigger);
        await dbContext.ObligationReminderTriggers.AddAsync(trigger, cancellationToken);
    }
}