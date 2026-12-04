using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Journal posting for deposit interest accrual (AST-06).</summary>
public static class DepositInterestLedgerPosting
{
    /// <summary>Posts deposit interest: debit deposit asset, credit income.</summary>
    public static SimpleLedgerPosting.Result Post(
        Guid journalEntryId,
        Guid ledgerId,
        Account depositAssetAccount,
        Account interestIncomeAccount,
        decimal amount,
        string currencyCode,
        DateOnly occurredOn,
        string? memo,
        ulong? actor,
        DateTimeOffset atUtc)
    {
        if (depositAssetAccount.LedgerId != ledgerId)
            throw new ArgumentException("Deposit account belongs to a different ledger.");

        if (interestIncomeAccount.LedgerId != ledgerId)
            throw new ArgumentException("Income account belongs to a different ledger.");

        if (depositAssetAccount.Type != AccountType.Asset)
            throw new ArgumentException("Deposit account must be an asset account.");

        if (interestIncomeAccount.Type != AccountType.Income)
            throw new ArgumentException("Interest income account must be income type.");

        if (depositAssetAccount.IsSystem || interestIncomeAccount.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");

        var code = currencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(depositAssetAccount.CurrencyCode, code, StringComparison.Ordinal) ||
            !string.Equals(interestIncomeAccount.CurrencyCode, code, StringComparison.Ordinal))
        {
            throw new ArgumentException("All legs must use the account functional currency.");
        }

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);
        entry.AddLine(Guid.CreateVersion7(), depositAssetAccount.Id, amount, code, createdBy: actor, occurredAtUtc: atUtc);
        entry.AddLine(Guid.CreateVersion7(), interestIncomeAccount.Id, -amount, code, createdBy: actor, occurredAtUtc: atUtc);
        entry.Post(actor, atUtc);

        return new SimpleLedgerPosting.Result(
            entry,
            LedgerTransactionKind.Income,
            depositAssetAccount.Id,
            interestIncomeAccount.Id,
            amount,
            code);
    }
}