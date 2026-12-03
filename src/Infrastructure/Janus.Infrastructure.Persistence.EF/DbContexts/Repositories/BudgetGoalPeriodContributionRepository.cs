using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetGoalPeriodContributionRepository(JanusDbContext dbContext) : IBudgetGoalPeriodContributionRepository
{
    public Task<BudgetGoalPeriodContribution?> GetForPeriodAndGoalForUpdateAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        Guid goalId,
        CancellationToken cancellationToken = default) =>
        dbContext.BudgetGoalPeriodContributions.FirstOrDefaultAsync(
            c => c.LedgerId == ledgerId && c.BudgetPeriodId == budgetPeriodId && c.BudgetSavingsGoalId == goalId,
            cancellationToken);

    public async Task<IReadOnlyList<BudgetGoalPeriodContribution>> ListForPeriodAsync(
        Guid ledgerId,
        Guid budgetPeriodId,
        CancellationToken cancellationToken = default) =>
        await dbContext.BudgetGoalPeriodContributions.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId && c.BudgetPeriodId == budgetPeriodId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetGoalPeriodContribution contribution, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(contribution);
        await dbContext.BudgetGoalPeriodContributions.AddAsync(contribution, cancellationToken);
    }
}