using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerExpenseSettlementRepository(JanusDbContext dbContext) : ILedgerExpenseSettlementRepository
{
    public async Task<IReadOnlyList<LedgerExpenseSettlement>> ListByLedgerAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerExpenseSettlements.AsNoTracking()
            .Where(s => s.LedgerId == ledgerId)
            .OrderByDescending(s => s.SettledOn)
            .ThenByDescending(s => s.CreatedAt)
            .ToListAsync(cancellationToken).ConfigureAwait(false);

    public async Task AddAsync(LedgerExpenseSettlement settlement, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settlement);
        await dbContext.LedgerExpenseSettlements.AddAsync(settlement, cancellationToken).ConfigureAwait(false);
    }
}