using Janus.Domain.Models.Core.Aggregate.BudgetGoals;
using Janus.Domain.Models.Core.Aggregate.BudgetGoals.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class BudgetGoalTemplateRepository(JanusDbContext dbContext) : IBudgetGoalTemplateRepository
{
    public Task<BudgetGoalTemplate?> GetByIdAsync(Guid ledgerId, Guid templateId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetGoalTemplates.AsNoTracking()
            .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == templateId, cancellationToken);

    public Task<BudgetGoalTemplate?> GetByIdForUpdateAsync(Guid ledgerId, Guid templateId, CancellationToken cancellationToken = default) =>
        dbContext.BudgetGoalTemplates.FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == templateId, cancellationToken);

    public Task<BudgetGoalTemplate?> GetByNameAsync(Guid ledgerId, string name, CancellationToken cancellationToken = default)
    {
        var trimmed = name.Trim();
        return dbContext.BudgetGoalTemplates.AsNoTracking()
            .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Name == trimmed, cancellationToken);
    }

    public async Task<IReadOnlyList<BudgetGoalTemplate>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.BudgetGoalTemplates.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId)
            .OrderBy(t => t.SortOrder)
            .ThenBy(t => t.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(BudgetGoalTemplate template, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(template);
        await dbContext.BudgetGoalTemplates.AddAsync(template, cancellationToken);
    }
}