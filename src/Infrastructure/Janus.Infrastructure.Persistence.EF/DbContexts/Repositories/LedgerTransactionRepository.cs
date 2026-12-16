using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerTransactionRepository(JanusDbContext dbContext) : ILedgerTransactionRepository
{
  public async Task AddAsync(LedgerTransaction transaction, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(transaction);
    await dbContext.LedgerTransactions.AddAsync(transaction, cancellationToken);
  }

  public Task<LedgerTransaction?> GetByIdAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) =>
    dbContext.LedgerTransactions.AsNoTracking()
      .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == transactionId, cancellationToken);

  public Task<LedgerTransaction?> GetByIdForUpdateAsync(Guid ledgerId, Guid transactionId, CancellationToken cancellationToken = default) =>
    dbContext.LedgerTransactions
      .Include("_categorySplits")
      .Include("_tagLinks")
      .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == transactionId, cancellationToken);

  public async Task<IReadOnlyList<LedgerTransaction>> ListForLedgerAsync(Guid ledgerId, CancellationToken cancellationToken = default) =>
    await dbContext.LedgerTransactions.AsNoTracking()
      .Include("_categorySplits")
      .Where(t => t.LedgerId == ledgerId)
      .OrderByDescending(t => t.OccurredOn)
      .ThenByDescending(t => t.CreatedAt)
      .ToListAsync(cancellationToken);

  public async Task<IReadOnlyList<LedgerTransaction>> ListForPrimaryAccountThroughAsync(
    Guid ledgerId,
    ulong primaryAccountId,
    DateOnly throughOn,
    CancellationToken cancellationToken = default) =>
    await dbContext.LedgerTransactions.AsNoTracking()
      .Include("_categorySplits")
      .Where(t => t.LedgerId == ledgerId
        && t.PrimaryAccountId == primaryAccountId
        && t.OccurredOn <= throughOn)
      .OrderBy(t => t.OccurredOn)
      .ThenBy(t => t.Id)
      .ToListAsync(cancellationToken);
}