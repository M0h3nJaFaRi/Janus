using Janus.Domain.Models.Core.Aggregate.Counterparties;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class CounterpartyLoanEntryRepository(JanusDbContext dbContext) : ICounterpartyLoanEntryRepository
{
    public async Task AddAsync(CounterpartyLoanEntry entry, CancellationToken cancellationToken = default)
    {
        await dbContext.CounterpartyLoanEntries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    public Task<CounterpartyLoanEntry?> GetByIdAsync(Guid ledgerId, Guid loanEntryId, CancellationToken cancellationToken = default) =>
        dbContext.CounterpartyLoanEntries.AsNoTracking()
            .FirstOrDefaultAsync(e => e.LedgerId == ledgerId && e.Id == loanEntryId, cancellationToken);

    public async Task<IReadOnlyList<CounterpartyLoanEntry>> ListByCounterpartyAsync(
        Guid ledgerId,
        Guid counterpartyId,
        CancellationToken cancellationToken = default) =>
        await dbContext.CounterpartyLoanEntries.AsNoTracking()
            .Where(e => e.LedgerId == ledgerId && e.CounterpartyId == counterpartyId)
            .OrderBy(e => e.OccurredOn)
            .ThenBy(e => e.CreatedAt)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}