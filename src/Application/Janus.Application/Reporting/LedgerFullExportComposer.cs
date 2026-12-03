using Janus.Application.Accounts;
using Janus.Application.Categories;
using Janus.Application.Contracts.LedgerTransactions.Classification;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Ledgers;
using Janus.Application.LedgerTransactions;
using Janus.Application.Tags;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;
namespace Janus.Application.Reporting;

public sealed class LedgerFullExportComposer(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    ITransactionCategoryRepository categories,
    ITransactionTagRepository tags,
    ILedgerTransactionRepository transactions,
    ILedgerTransactionClassificationRepository classification)
{
    public const int CurrentFormatVersion = 1;

    public async Task<LedgerFullExportPayloadDto> ComposeAsync(Guid ledgerId, CancellationToken cancellationToken)
    {
        var ledger = await ledgers.GetByIdAsync(ledgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new Common.Domain.Exceptions.Adapters.NotFoundException("Ledger", ledgerId);

        var accountRows = await accounts.ListForLedgerAsync(ledgerId, cancellationToken).ConfigureAwait(false);
        var categoryRows = await categories.ListForLedgerAsync(ledgerId, cancellationToken).ConfigureAwait(false);
        var tagRows = await tags.ListForLedgerAsync(ledgerId, cancellationToken).ConfigureAwait(false);
        var transactionRows = await transactions.ListForLedgerAsync(ledgerId, cancellationToken).ConfigureAwait(false);

        var classifications = new List<LedgerTransactionExportClassificationDto>();
        foreach (var transaction in transactionRows)
        {
            var splits = await classification.GetSplitsAsync(ledgerId, transaction.Id, cancellationToken).ConfigureAwait(false);
            var tagIds = await classification.GetTagIdsAsync(ledgerId, transaction.Id, cancellationToken).ConfigureAwait(false);

            if (splits.Count == 0 && tagIds.Count == 0)
                continue;

            var splitDtos = splits.Select(s => new LedgerTransactionCategorySplitDto(s.CategoryId, s.Amount)).ToList();
            classifications.Add(new LedgerTransactionExportClassificationDto(
                transaction.Id,
                new LedgerTransactionClassificationDto(transaction.Id, splitDtos, tagIds)));
        }

        return new LedgerFullExportPayloadDto(
            CurrentFormatVersion,
            DateTimeOffset.UtcNow,
            ledger.ToDto(),
            accountRows.Select(a => a.ToDto()).ToList(),
            categoryRows.Select(c => c.ToDto()).ToList(),
            tagRows.Select(t => t.ToDto()).ToList(),
            transactionRows.Select(t => t.ToDto()).ToList(),
            classifications);
    }
}