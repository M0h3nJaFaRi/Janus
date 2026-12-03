using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetSavingsGoalRepository(JanusDbContext dbContext) : IBudgetSavingsGoalRepository
{
    public Task<BudgetSavingsGoal?> GetByIdAsync(Guid ledgerId, Guid goalId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetSavingsGoals.AsNoTracking()
            .FirstOrDefaultAsync(g => g.LedgerId == ledgerId && g.Id == goalId, cancellationToken);

    public Task<BudgetSavingsGoal?> GetByIdForUpdateAsync(Guid ledgerId, Guid goalId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetSavingsGoals.FirstOrDefaultAsync(g => g.LedgerId == ledgerId && g.Id == goalId, cancellationToken);

    public Task<BudgetSavingsGoal?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        return dbContext.BudgetSavingsGoals.AsNoTracking()
            .FirstOrDefaultAsync(g => g.LedgerId == ledgerId && g.Name == trimmed, cancellationToken);
    }

    public Task<BudgetSavingsGoal?> GetEmergencyFundAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetSavingsGoals.AsNoTracking()
            .FirstOrDefaultAsync(g => g.LedgerId == ledgerId && g.Kind == BudgetSavingsGoalKind.EmergencyFund, cancellationToken);

    public async Task<IReadOnlyList<BudgetSavingsGoal>> ListActiveForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.BudgetSavingsGoals.AsNoTracking()
            .Where(g => g.LedgerId == ledgerId)
            .OrderBy(g => g.Priority)
            .ThenBy(g => g.SortOrder)
            .ThenBy(g => g.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetSavingsGoal goal, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(goal);
        await dbContext.BudgetSavingsGoals.AddAsync(goal, cancellationToken);
    }
}