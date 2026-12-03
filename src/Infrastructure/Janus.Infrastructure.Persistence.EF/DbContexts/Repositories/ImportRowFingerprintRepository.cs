using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ImportRowFingerprintRepository(JanusDbContext dbContext) : IImportRowFingerprintRepository
{
    public Task<ImportRowFingerprint?> GetByHashAsync(Guid ledgerId, string contentHash, CancellationToken cancellationToken = default) =>
        dbContext.ImportRowFingerprints.AsNoTracking()
            .FirstOrDefaultAsync(
                f => f.LedgerId == ledgerId && f.ContentHash == contentHash.Trim().ToLowerInvariant(),
                cancellationToken);

    public async Task AddAsync(ImportRowFingerprint fingerprint, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fingerprint);
        await dbContext.ImportRowFingerprints.AddAsync(fingerprint, cancellationToken);
    }
}