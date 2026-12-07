using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Assets;

internal static class DepositInterestAccrualPoster
{
    public static async Task<Guid> PostAsync(
        AssetDepositInterestAccrual accrual,
        AssetDepositInterestPlan plan,
        ulong depositAssetAccountId,
        MonthLockPostingGuard monthLock,
        IAccountRepository accounts,
        IJournalEntryRepository journalEntries,
        ILedgerTransactionRepository transactions,
        IJanusUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        if (accrual.Status == AssetDepositInterestAccrualStatus.Posted && accrual.LedgerTransactionId is { } existing)
            return existing;

        await monthLock.EnsureAllowsPostingAsync(accrual.LedgerId, accrual.PeriodEndOn, cancellationToken).ConfigureAwait(false);

        var depositAccount = await accounts.GetByIdAsync(accrual.LedgerId, depositAssetAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", depositAssetAccountId);
        var incomeAccount = await accounts.GetByIdAsync(accrual.LedgerId, plan.IncomeAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", plan.IncomeAccountId);

        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;
        var memo = "Deposit interest accrual";

        var posting = DepositInterestLedgerPosting.Post(
            journalId,
            accrual.LedgerId,
            depositAccount,
            incomeAccount,
            accrual.InterestAmount,
            accrual.CurrencyCode,
            accrual.PeriodEndOn,
            memo,
            actor: null,
            atUtc: at);

        var facade = LedgerTransaction.Create(
            txnId,
            accrual.LedgerId,
            posting.Kind,
            posting.Entry.Id,
            accrual.PeriodEndOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            memo,
            createdBy: null);

        await journalEntries.AddAsync(posting.Entry, cancellationToken).ConfigureAwait(false);
        await transactions.AddAsync(facade, cancellationToken).ConfigureAwait(false);

        accrual.MarkPosted(facade.Id, occurredAtUtc: at);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return facade.Id;
    }
}