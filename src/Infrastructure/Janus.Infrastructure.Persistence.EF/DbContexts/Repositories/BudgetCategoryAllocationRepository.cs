using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetCategoryAllocationRepository(JanusDbContext dbContext) : IBudgetCategoryAllocationRepository
{
    public Task<BudgetCategoryAllocation?> GetByPeriodAndCategoryAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid categoryId,
        CancellationToken cancellationToken = default) =>
        dbContext.BudgetCategoryAllocations.AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.LedgerId == ledgerId && a.BudgetPeriodId == budgetPeriodId && a.CategoryId == categoryId,
                cancellationToken);

    public Task<BudgetCategoryAllocation?> GetByPeriodAndCategoryForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid categoryId,
        CancellationToken cancellationToken = default) =>
        dbContext.BudgetCategoryAllocations.FirstOrDefaultAsync(
            a => a.LedgerId == ledgerId && a.BudgetPeriodId == budgetPeriodId && a.CategoryId == categoryId,
            cancellationToken);

    public async Task<IReadOnlyList<BudgetCategoryAllocation>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default) =>
        await dbContext.BudgetCategoryAllocations.AsNoTracking()
            .Where(a => a.LedgerId == ledgerId && a.BudgetPeriodId == budgetPeriodId)
            .OrderBy(a => a.CategoryId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetCategoryAllocation allocation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        await dbContext.BudgetCategoryAllocations.AddAsync(allocation, cancellationToken);
    }
}