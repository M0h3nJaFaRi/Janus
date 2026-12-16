using Janus.Domain.Models.Core.Aggregate.SavedSearches;
using Janus.Domain.Models.Core.Aggregate.SavedSearches.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerSavedSearchFilterRepository(JanusDbContext dbContext) : ILedgerSavedSearchFilterRepository
{
    public async Task AddAsync(LedgerSavedSearchFilter filter, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        await dbContext.LedgerSavedSearchFilters.AddAsync(filter, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerSavedSearchFilter?> GetByIdAsync(Guid ledgerId, Guid filterId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerSavedSearchFilters.AsNoTracking()
            .FirstOrDefaultAsync(f => f.LedgerId == ledgerId && f.Id == filterId, cancellationToken);

    public Task<LedgerSavedSearchFilter?> GetByIdForUpdateAsync(Guid ledgerId, Guid filterId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerSavedSearchFilters
            .FirstOrDefaultAsync(f => f.LedgerId == ledgerId && f.Id == filterId, cancellationToken);

    public async Task<IReadOnlyList<LedgerSavedSearchFilter>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerSavedSearchFilters.AsNoTracking()
            .Where(f => f.LedgerId == ledgerId)
            .OrderBy(f => f.Name)
            .ThenBy(f => f.Id)
            .ToListAsync(cancellationToken);
}