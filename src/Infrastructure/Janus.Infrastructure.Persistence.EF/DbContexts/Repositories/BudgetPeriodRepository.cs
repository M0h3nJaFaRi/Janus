using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetPeriodRepository(JanusDbContext dbContext) : IBudgetPeriodRepository
{
    public Task<BudgetPeriod?> GetByIdAsync(Guid ledgerId, Guid periodId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetPeriods.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == periodId, cancellationToken);

    public Task<BudgetPeriod?> GetJalaliMonthAsync(
        Guid ledgerId,
        int jalaliYear,
        int jalaliMonth,
        CancellationToken cancellationToken = default) =>
        dbContext.BudgetPeriods.AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.LedgerId == ledgerId && p.JalaliYear == jalaliYear && p.JalaliMonth == jalaliMonth,
                cancellationToken);

    public Task<BudgetPeriod?> GetContainingDateAsync(Guid ledgerId, DateOnly occurredOn, CancellationToken cancellationToken = default) =>
        dbContext.BudgetPeriods.AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.LedgerId == ledgerId && p.StartOn <= occurredOn && p.EndOn >= occurredOn,
                cancellationToken);

    public async Task<IReadOnlyList<BudgetPeriod>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.BudgetPeriods.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId)
            .OrderByDescending(p => p.JalaliYear)
            .ThenByDescending(p => p.JalaliMonth)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetPeriod period, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(period);
        await dbContext.BudgetPeriods.AddAsync(period, cancellationToken);
    }
}