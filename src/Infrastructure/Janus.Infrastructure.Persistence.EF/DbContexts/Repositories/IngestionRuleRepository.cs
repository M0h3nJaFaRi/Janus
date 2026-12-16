using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class IngestionRuleRepository(JanusDbContext dbContext) : IIngestionRuleRepository
{
    public Task<IngestionRule?> GetByIdAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
        dbContext.IngestionRules.AsNoTracking()
            .FirstOrDefaultAsync(r => r.LedgerId == ledgerId && r.Id == ruleId, cancellationToken);

    public async Task<IReadOnlyList<IngestionRule>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.IngestionRules.AsNoTracking()
            .Where(r => r.LedgerId == ledgerId)
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Id)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(IngestionRule rule, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(rule);
        await dbContext.IngestionRules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
    }

    public Task<IngestionRule?> GetByIdForUpdateAsync(Guid ledgerId, Guid ruleId, CancellationToken cancellationToken = default) =>
        dbContext.IngestionRules.FirstOrDefaultAsync(r => r.LedgerId == ledgerId && r.Id == ruleId, cancellationToken);
}