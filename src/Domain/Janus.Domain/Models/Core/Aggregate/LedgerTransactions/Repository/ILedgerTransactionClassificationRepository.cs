using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;

/// <summary>
/// Splits and tag links for LED-04..06.
/// </summary>
public interface ILedgerTransactionClassificationRepository
{
    Task ReplaceSplitsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        IReadOnlyList<LedgerTransactionCategorySplit> splits,
        CancellationToken cancellationToken = default);

    Task ReplaceTagsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        IReadOnlyList<LedgerTransactionTagLink> links,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerTransactionCategorySplit>> GetSplitsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> GetTagIdsAsync(
        Guid ledgerId,
        Guid ledgerTransactionId,
        CancellationToken cancellationToken = default);
}