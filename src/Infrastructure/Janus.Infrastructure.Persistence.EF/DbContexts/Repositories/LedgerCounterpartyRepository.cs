using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerCounterpartyRepository(JanusDbContext dbContext) : ILedgerCounterpartyRepository
{
    public async Task AddAsync(LedgerCounterparty counterparty, CancellationToken cancellationToken = default)
    {
        await dbContext.LedgerCounterparties.AddAsync(counterparty, cancellationToken).ConfigureAwait(false);
    }

    public Task<LedgerCounterparty?> GetByIdAsync(Guid ledgerId, Guid counterpartyId, CancellationToken cancellationToken = default) =>
        dbContext.LedgerCounterparties.AsNoTracking()
            .FirstOrDefaultAsync(c => c.LedgerId == ledgerId && c.Id == counterpartyId, cancellationToken);

    public async Task<IReadOnlyList<LedgerCounterparty>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await dbContext.LedgerCounterparties.AsNoTracking()
            .Where(c => c.LedgerId == ledgerId)
            .OrderBy(c => c.DisplayName)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}