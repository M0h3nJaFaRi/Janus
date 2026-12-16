using Common.Application.Exceptions.Adapters;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ledger.BulkEdit;
using Janus.Application.Contracts.LedgerTransactions.Classification;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Tags.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.LedgerProductivity;

internal static class LedgerBulkEditExecutor
{
    public static async Task CaptureAndApplyAsync(
        LedgerTransaction txn,
        BulkEditPatchDto patch,
        MonthLockPostingGuard monthLock,
        Guid ledgerId,
        ITransactionCategoryRepository categories,
        ITransactionTagRepository tags,
        CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(ledgerId, txn.OccurredOn, cancellationToken).ConfigureAwait(false);

        if (patch.ChangeMemo)
            txn.UpdateMemo(patch.Memo);

        if (patch.ChangeClassification)
        {
            if (patch.Splits is null || patch.TagIds is null)
                throw new ValidationException(
                    new Dictionary<string, string[]> { ["Patch"] = ["Splits and TagIds are required when ChangeClassification is true."] });

            TransactionSplitRules.EnsureSplitsSumToTotal(
                txn.Amount,
                patch.Splits.Select(s => s.Amount).ToList());

            foreach (var split in patch.Splits)
            {
                _ = await categories.GetByIdAsync(ledgerId, split.CategoryId, cancellationToken).ConfigureAwait(false)
                    ?? throw new NotFoundException("TransactionCategory", split.CategoryId);
            }

            foreach (var tagId in patch.TagIds)
            {
                _ = await tags.GetByIdAsync(ledgerId, tagId, cancellationToken).ConfigureAwait(false)
                    ?? throw new NotFoundException("TransactionTag", tagId);
            }

            var splitEntities = patch.Splits.Select(s =>
                LedgerTransactionCategorySplit.Create(
                    Guid.CreateVersion7(),
                    ledgerId,
                    txn.Id,
                    s.CategoryId,
                    s.Amount)).ToList();

            var tagLinks = patch.TagIds.Select(tagId =>
                LedgerTransactionTagLink.Create(
                    Guid.CreateVersion7(),
                    ledgerId,
                    txn.Id,
                    tagId)).ToList();

            txn.ReplaceClassification(splitEntities, tagLinks);
        }
    }

    public static async Task RestoreSnapshotAsync(
        LedgerTransaction txn,
        BulkEditTransactionSnapshot snapshot,
        MonthLockPostingGuard monthLock,
        Guid ledgerId,
        CancellationToken cancellationToken)
    {
        await monthLock.EnsureAllowsPostingAsync(ledgerId, txn.OccurredOn, cancellationToken).ConfigureAwait(false);

        txn.UpdateMemo(snapshot.Memo);

        var splitEntities = snapshot.Splits.Select(s =>
            LedgerTransactionCategorySplit.Create(
                Guid.CreateVersion7(),
                ledgerId,
                txn.Id,
                s.CategoryId,
                s.Amount)).ToList();

        var tagLinks = snapshot.TagIds.Select(tagId =>
            LedgerTransactionTagLink.Create(
                Guid.CreateVersion7(),
                ledgerId,
                txn.Id,
                tagId)).ToList();

        txn.ReplaceClassification(splitEntities, tagLinks);
    }
}