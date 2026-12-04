using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Obligations;

internal static class PayableObligationSettlement
{
    internal sealed record PostingBundle(JournalEntry Entry, LedgerTransaction Facade, SimpleLedgerPosting.Result Posting);

    internal static PostingBundle Build(
        Guid ledgerId,
        Account obligationAccount,
        Account liquidAccount,
        decimal amount,
        string currencyCode,
        DateOnly paidOn,
        string? memo)
    {
        var journalId = Guid.CreateVersion7();
        var txnId = Guid.CreateVersion7();
        var at = DateTimeOffset.UtcNow;

        var posting = InstallmentLedgerPosting.PostInstallmentSettlement(
            ObligationDirection.Payable,
            journalId,
            ledgerId,
            obligationAccount,
            liquidAccount,
            amount,
            currencyCode,
            paidOn,
            memo,
            actor: null,
            atUtc: at);

        var facade = LedgerTransaction.Create(
            txnId,
            ledgerId,
            posting.Kind,
            posting.Entry.Id,
            paidOn,
            posting.Amount,
            posting.CurrencyCode,
            posting.PrimaryAccountId,
            posting.CounterAccountId,
            memo,
            createdBy: null);

        return new PostingBundle(posting.Entry, facade, posting);
    }
}