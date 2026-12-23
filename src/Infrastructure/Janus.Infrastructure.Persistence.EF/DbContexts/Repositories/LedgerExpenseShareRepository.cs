using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerExpenseShareRepository(JanusDbContext dbContext) : ILedgerExpenseShareRepository
{
    private IQueryable<LedgerExpenseShare> Query(bool tracking) =>
        (tracking ? dbContext.LedgerExpenseShares : dbContext.LedgerExpenseShares.AsNoTracking())
        .Include("_participants");

    public Task<LedgerExpenseShare?> GetByIdAsync(Guid ledgerId, Guid expenseShareId, CancellationToken cancellationToken = default) =>
        Query(false).FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == expenseShareId, cancellationToken);

    public Task<LedgerExpenseShare?> GetByIdForUpdateAsync(Guid ledgerId, Guid expenseShareId, CancellationToken cancellationToken = default) =>
        Query(true).FirstOrDefaultAsync(s => s.LedgerId == ledgerId && s.Id == expenseShareId, cancellationToken);

    public async Task<IReadOnlyList<LedgerExpenseShare>> ListByLedgerAsync(
        Guid ledgerId,
        bool includeSettled,
        CancellationToken cancellationToken = default)
    {
        var query = Query(false).Where(s => s.LedgerId == ledgerId);
        if (!includeSettled)
            query = query.Where(s => !s.IsSettled);

        return await query.OrderByDescending(s => s.ExpenseOn).ThenByDescending(s => s.CreatedAt).ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public Task<IReadOnlyList<LedgerExpenseShare>> ListUnsettledByLedgerAsync(
        Guid ledgerId,
        CancellationToken cancellationToken = default) =>
        ListByLedgerAsync(ledgerId, includeSettled: false, cancellationToken);

    public async Task AddAsync(LedgerExpenseShare share, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(share);
        await dbContext.LedgerExpenseShares.AddAsync(share, cancellationToken).ConfigureAwait(false);
    }
}