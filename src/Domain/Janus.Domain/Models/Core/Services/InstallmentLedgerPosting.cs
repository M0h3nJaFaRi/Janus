using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Journal postings for installment pay/collect (OBL-01 / OBL-14).</summary>
public static class InstallmentLedgerPosting
{
    /// <inheritdoc cref="SimpleLedgerPosting.Result"/>
    public static SimpleLedgerPosting.Result PostInstallmentSettlement(
        ObligationDirection direction,
        Guid journalEntryId,
        Guid ledgerId,
        Account obligationAccount,
        Account liquidAccount,
        decimal amount,
        string currencyCode,
        DateOnly occurredOn,
        string? memo,
        ulong? actor,
        DateTimeOffset atUtc)
    {
        ValidateObligationAccount(obligationAccount, ledgerId, direction);
        ValidateLiquid(liquidAccount, ledgerId);
        EnsureCurrency(currencyCode, obligationAccount, liquidAccount);

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);

        if (direction == ObligationDirection.Payable)
        {
            entry.AddLine(Guid.CreateVersion7(), obligationAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
            entry.AddLine(Guid.CreateVersion7(), liquidAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        }
        else
        {
            entry.AddLine(Guid.CreateVersion7(), liquidAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
            entry.AddLine(Guid.CreateVersion7(), obligationAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        }

        entry.Post(actor, atUtc);

        return new SimpleLedgerPosting.Result(
            entry,
            LedgerTransactionKind.Transfer,
            liquidAccount.Id,
            obligationAccount.Id,
            amount,
            currencyCode.Trim().ToUpperInvariant());
    }

    private static void ValidateLiquid(Account account, Guid ledgerId)
    {
        if (account.LedgerId != ledgerId)
            throw new ArgumentException("Account belongs to a different ledger.");

        if (account.Type != AccountType.Asset)
            throw new ArgumentException("Liquid accounts must be asset accounts.");

        if (account.LiquidKind is null)
            throw new ArgumentException("Account is not a liquid user account.");

        if (account.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");
    }

    private static void ValidateObligationAccount(Account account, Guid ledgerId, ObligationDirection direction)
    {
        if (account.LedgerId != ledgerId)
            throw new ArgumentException("Account belongs to a different ledger.");

        if (account.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");

        if (direction == ObligationDirection.Payable)
        {
            if (account.Type != AccountType.Liability)
                throw new ArgumentException("Payable installments require a liability obligation account.");
        }
        else if (account.Type != AccountType.Asset)
        {
            throw new ArgumentException("Receivable installments require an asset obligation account.");
        }
    }

    private static void EnsureCurrency(string currencyCode, Account a, Account b)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(a.CurrencyCode, code, StringComparison.Ordinal) ||
            !string.Equals(b.CurrencyCode, code, StringComparison.Ordinal))
        {
            throw new ArgumentException("All legs must use the account functional currency in this slice.");
        }
    }
}