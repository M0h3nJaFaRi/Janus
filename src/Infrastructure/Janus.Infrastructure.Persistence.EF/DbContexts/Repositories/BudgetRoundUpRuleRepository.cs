using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetRoundUpRuleRepository(JanusDbContext dbContext) : IBudgetRoundUpRuleRepository
{
    public Task<BudgetRoundUpRule?> GetByLedgerIdAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetRoundUpRules.AsNoTracking()
            .FirstOrDefaultAsync(r => r.LedgerId == ledgerId, cancellationToken);

    public Task<BudgetRoundUpRule?> GetByLedgerIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetRoundUpRules.FirstOrDefaultAsync(r => r.LedgerId == ledgerId, cancellationToken);

    public async Task AddAsync(BudgetRoundUpRule rule, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rule);
        await dbContext.BudgetRoundUpRules.AddAsync(rule, cancellationToken);
    }
}