using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerLiabilityProfileRepository(JanusDbContext dbContext) : ILedgerLiabilityProfileRepository
{
    public Task<LedgerLiabilityProfile?> GetByIdAsync(Guid ledgerId, Guid profileId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerLiabilityProfiles
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.Id == profileId, cancellationToken);

    public Task<LedgerLiabilityProfile?> GetByAccountIdAsync(Guid ledgerId, ulong accountId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerLiabilityProfiles.AsNoTracking()
            .FirstOrDefaultAsync(p => p.LedgerId == ledgerId && p.AccountId == accountId, cancellationToken);

    public async Task<IReadOnlyList<LedgerLiabilityProfile>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerLiabilityProfiles.AsNoTracking()
            .Where(p => p.LedgerId == ledgerId)
            .OrderBy(p => p.AccountId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(LedgerLiabilityProfile profile, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(profile);
        await dbContext.LedgerLiabilityProfiles.AddAsync(profile, cancellationToken);
    }
}