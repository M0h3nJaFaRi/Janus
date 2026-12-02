using Janus.Domain.Models.Core.Aggregate.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerRepository(JanusDbContext dbContext) : ILedgerRepository
{
    public Task<bool> ExistsAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.Ledgers.AsNoTracking().AnyAsync(l => l.Id == ledgerId, cancellationToken);

    public Task<Ledger?> GetByIdAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.Ledgers.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == ledgerId, cancellationToken);

    public async Task<IReadOnlyList<Ledger>> ListByIdsAsync(IReadOnlyCollection<Guid> ledgerIds, CancellationToken cancellationToken = default)
    {
        if (ledgerIds.Count == 0)
            return [];

        return await dbContext.Ledgers.AsNoTracking()
            .Where(l => ledgerIds.Contains(l.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Ledger ledger, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ledger);
        await dbContext.Ledgers.AddAsync(ledger, cancellationToken);
    }

    public Task<Ledger?> GetByIdForUpdateAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        dbContext.Ledgers.FirstOrDefaultAsync(l => l.Id == ledgerId, cancellationToken);
}