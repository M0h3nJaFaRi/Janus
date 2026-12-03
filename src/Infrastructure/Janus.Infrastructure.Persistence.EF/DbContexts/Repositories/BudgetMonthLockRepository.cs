using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetMonthLockRepository(JanusDbContext dbContext) : IBudgetMonthLockRepository
{
    public Task<BudgetMonthLock?> GetByPeriodIdAsync(Guid ledgerId, Guid budgetPeriodId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetMonthLocks.AsNoTracking()
            .FirstOrDefaultAsync(l => l.LedgerId == ledgerId && l.BudgetPeriodId == budgetPeriodId, cancellationToken);

    public Task<BudgetMonthLock?> GetForUpdateByPeriodIdAsync(Guid ledgerId, Guid budgetPeriodId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetMonthLocks
            .FirstOrDefaultAsync(l => l.LedgerId == ledgerId && l.BudgetPeriodId == budgetPeriodId, cancellationToken);

    public Task<BudgetMonthLock?> GetLockedForDateAsync(Guid ledgerId, DateOnly occurredOn, CancellationToken cancellationToken = default) =>
        (from p in dbContext.BudgetPeriods.AsNoTracking()
         join l in dbContext.BudgetMonthLocks.AsNoTracking() on p.Id equals l.BudgetPeriodId
         where p.LedgerId == ledgerId
               && p.StartOn <= occurredOn
               && p.EndOn >= occurredOn
               && l.Status == BudgetMonthLockStatus.Locked
         select l).FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(BudgetMonthLock monthLock, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(monthLock);
        await dbContext.BudgetMonthLocks.AddAsync(monthLock, cancellationToken);
    }

    public async Task AddUnlockAuditAsync(BudgetMonthUnlockAudit audit, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(audit);
        await dbContext.BudgetMonthUnlockAudits.AddAsync(audit, cancellationToken);
    }

    public async Task<IReadOnlyList<BudgetMonthUnlockAudit>> ListUnlockAuditsAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default) =>
        await dbContext.BudgetMonthUnlockAudits.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId && a.BudgetPeriodId == budgetPeriodId)
            .OrderByDescending(a => a.UnlockedAtUtc)
            .ToListAsync(cancellationToken);
}