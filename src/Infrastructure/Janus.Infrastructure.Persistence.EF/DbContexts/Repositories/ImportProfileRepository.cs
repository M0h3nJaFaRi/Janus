using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ImportProfileRepository(JanusDbContext dbContext) : IImportProfileRepository
{
    public Task<ImportProfile?> GetByIdAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default) =>
        dbContext.ImportProfiles.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == profileId, cancellationToken);

    public async Task<IReadOnlyList<ImportProfile>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.ImportProfiles.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(ImportProfile profile, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(profile);
        await dbContext.ImportProfiles.AddAsync(profile, cancellationToken);
    }

    public Task<ImportProfile?> GetByIdForUpdateAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default) =>
        dbContext.ImportProfiles.FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == profileId, cancellationToken);
}