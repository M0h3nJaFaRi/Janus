using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerRecurringRuleRepository(JanusDbContext dbContext) : ILedgerRecurringRuleRepository
{
    public Task<LedgerRecurringRule?> GetByIdAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringRules.AsNoTracking()
            .FirstOrDefaultAsync(r => r.LedgerId == ledgerId && r.Id == ruleId, cancellationToken);

    public Task<LedgerRecurringRule?> GetByIdForUpdateAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringRules.FirstOrDefaultAsync(r => r.LedgerId == ledgerId && r.Id == ruleId, cancellationToken);

    public async Task<IReadOnlyList<LedgerRecurringRule>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerRecurringRules.AsNoTracking()
            .Where(r => r.LedgerId == ledgerId)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<LedgerRecurringRule>> ListActiveForMaterializationAsync(CancellationToken cancellationToken = default) =>
        await dbContext.LedgerRecurringRules.AsNoTracking()
            .Where(r => r.Status == LedgerRecurringRuleStatus.Active)
            .ToListAsync(cancellationToken);

    public Task AddAsync(LedgerRecurringRule rule, CancellationToken cancellationToken = default) =>
        dbContext.LedgerRecurringRules.AddAsync(rule, cancellationToken).AsTask();
}