using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Persistence;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Categories.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

using Janus.Application.LedgerTransactions;

namespace Janus.Application.LedgerRecurring;

internal static class RecurringOccurrencePoster
{
    public static async Task<Guid> PostAsync(
        LedgerRecurringRule rule,
        LedgerRecurringOccurrence occurrence,
        MonthLockPostingGuard monthLock,
        ILedgerRepository ledgers,
        IAccountRepository accounts,
        IJournalEntryRepository journalEntries,
        ILedgerTransactionRepository transactions,
        ITransactionCategoryRepository categories,
        ILedgerTransactionClassificationRepository classification,
        IJanusUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (occurrence.Status == LedgerRecurringOccurrenceStatus.Posted && occurrence.LedgerTransactionId is { } existing)
            return existing;

        if (occurrence.Status == LedgerRecurringOccurrenceStatus.Skipped)
            throw new InvalidOperationException("Cannot post a skipped occurrence.");

        var amount = occurrence.ResolveAmount(rule.Amount);
        var occurredOn = occurrence.ResolveOccurredOn();

        await monthLock.EnsureAllowsPostingAsync(rule.LedgerId, occurredOn, cancellationToken).ConfigureAwait(false);
        var memo = occurrence.ResolveMemo(rule.Memo);
        var at = DateTimeOffset.UtcNow;

        var ledger = await ledgers.GetByIdAsync(rule.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", rule.LedgerId);

        var primary = await accounts.GetByIdAsync(rule.LedgerId, rule.PrimaryAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", rule.PrimaryAccountId);
        var counter = await accounts.GetByIdAsync(rule.LedgerId, rule.CounterAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", rule.CounterAccountId);

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();

        SimpleLedgerPosting.Result posting = rule.TransactionKind switch
        {
            LedgerTransactionKind.Income => SimpleLedgerPosting.PostIncome(
                journalId, rule.LedgerId, primary, counter, amount, rule.CurrencyCode, occurredOn, memo, actor: null, atUtc: at),
            LedgerTransactionKind.Expense => SimpleLedgerPosting.PostExpense(
                journalId, rule.LedgerId, primary, counter, amount, rule.CurrencyCode, occurredOn, memo, actor: null, atUtc: at),
            LedgerTransactionKind.Transfer => SimpleLedgerPosting.PostTransfer(
                journalId, rule.LedgerId, ledger.BaseCurrencyCode, primary, counter, amount, rule.CurrencyCode, rule.ExchangeRate, occurredOn, memo, actor: null, atUtc: at),
            _ => throw new InvalidOperationException("Unsupported recurring transaction kind."),
        };

        var facade = LedgerTransaction.Create(
            txnId,
            rule.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            occurredOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);

        if (rule.CategoryId is { } categoryId && rule.TransactionKind == LedgerTransactionKind.Expense)
        {
            _ = await categories.GetByIdAsync(rule.LedgerId, categoryId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("TransactionCategory", categoryId);

            TransactionSplitRules.EnsureSplitsSumToTotal(amount, [amount]);
            var split = LedgerTransactionCategorySplit.Create(
                Guid.CreateVersion7(),
                rule.LedgerId,
                facade.Id,
                categoryId,
                amount);

            await classification.ReplaceSplitsAsync(rule.LedgerId, facade.Id, [split], cancellationToken).ConfigureAwait(false);
        }

        occurrence.MarkPosted(facade.Id, occurredAtUtc: at);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return facade.Id;
    }
}