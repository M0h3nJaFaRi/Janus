using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class LedgerTransactionClassificationRepository(JanusDbContext dbContext) : ILedgerTransactionClassificationRepository
{
    public async Task ReplaceSplitsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        IReadOnlyList<LedgerTransactionCategorySplit> splits,
        CancellationToken cancellationToken = default)
    {
        var transaction = await LoadForUpdateAsync(ledgerId, ledgerTransactionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Ledger transaction was not found for classification update.");

        transaction.ReplaceCategorySplits(splits);
    }

    public async Task ReplaceTagsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        IReadOnlyList<LedgerTransactionTagLink> links,
        CancellationToken cancellationToken = default)
    {
        var transaction = await LoadForUpdateAsync(ledgerId, ledgerTransactionId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException("Ledger transaction was not found for classification update.");

        transaction.ReplaceTagLinks(links);
    }

    public async Task<IReadOnlyList<LedgerTransactionCategorySplit>> GetSplitsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerTransactionCategorySplits.AsNoTracking()
            .Where(s => s.LedgerId == ledgerId && s.LedgerTransactionId == ledgerTransactionId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetTagIdsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default) =>
        await dbContext.LedgerTransactionTagLinks.AsNoTracking()
            .Where(l => l.LedgerId == ledgerId && l.LedgerTransactionId == ledgerTransactionId)
            .Select(l => l.TagId)
            .ToListAsync(cancellationToken);

    private Task<LedgerTransaction?> LoadForUpdateAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken) =>
        dbContext.LedgerTransactions
            .Include("_categorySplits")
            .Include("_tagLinks")
            .FirstOrDefaultAsync(t => t.LedgerId == ledgerId && t.Id == ledgerTransactionId, cancellationToken);
}