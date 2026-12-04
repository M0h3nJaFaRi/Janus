using Janus.Domain.Models.Core.Aggregate.ChequeBooks;
using Janus.Domain.Models.Core.Aggregate.ChequeBooks.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ChequeBookRepository(JanusDbContext dbContext) : IChequeBookRepository
{
    private IQueryable<ChequeBook> ForLedger(Guid ledgerId) =>
        dbContext.ChequeBooks.Where(b => b.LedgerId == ledgerId);

    public Task<ChequeBook?> GetByIdAsync(Guid ledgerId, Guid chequeBookId, CancellationToken cancellationToken = default) =>
        ForLedger(ledgerId).AsNoTracking()
            .Include("_leaves")
            .FirstOrDefaultAsync(b => b.Id == chequeBookId, cancellationToken);

    public Task<ChequeBook?> GetByIdForUpdateAsync(Guid ledgerId, Guid chequeBookId, CancellationToken cancellationToken = default) =>
        ForLedger(ledgerId)
            .Include("_leaves")
            .FirstOrDefaultAsync(b => b.Id == chequeBookId, cancellationToken);

    public async Task<IReadOnlyList<ChequeBook>> ListAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
        await ForLedger(ledgerId).AsNoTracking()
            .Include("_leaves")
            .OrderBy(b => b.Title)
            .ToListAsync(cancellationToken);

    public Task AddAsync(ChequeBook chequeBook, CancellationToken cancellationToken = default)
    {
        dbContext.ChequeBooks.Add(chequeBook);
        return Task.CompletedTask;
    }
}