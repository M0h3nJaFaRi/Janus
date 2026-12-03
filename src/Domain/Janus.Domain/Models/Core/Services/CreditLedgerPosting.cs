using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Journal postings for credit-card and BNPL liabilities (LED-12).
/// </summary>
public static class CreditLedgerPosting
{
    /// <inheritdoc cref="SimpleLedgerPosting.Result"/>
    public static SimpleLedgerPosting.Result PostCreditPurchase(
        Guid journalEntryId,
        Guid ledgerId,
        Account liabilityAccount,
        Account expenseAccount,
        decimal amount,
        string currencyCode,
        DateOnly occurredOn,
        string? memo,
        ulong? actor,
        DateTimeOffset atUtc)
    {
        ValidateLiability(liabilityAccount, ledgerId);
        ValidateIncomeExpense(expenseAccount, ledgerId, AccountType.Expense);
        EnsureCurrency(currencyCode, liabilityAccount, expenseAccount);

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);
        entry.AddLine(Guid.CreateVersion7(), expenseAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        entry.AddLine(Guid.CreateVersion7(), liabilityAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        entry.Post(actor, atUtc);

        return new SimpleLedgerPosting.Result(
            entry,
            LedgerTransactionKind.Expense,
            liabilityAccount.Id,
            expenseAccount.Id,
            amount,
            currencyCode.Trim().ToUpperInvariant());
    }

    /// <summary>Payment from a liquid asset account that reduces liability balance.</summary>
    public static SimpleLedgerPosting.Result PostLiabilityPayment(
        Guid journalEntryId,
        Guid ledgerId,
        Account liquidAccount,
        Account liabilityAccount,
        decimal amount,
        string currencyCode,
        DateOnly occurredOn,
        string? memo,
        ulong? actor,
        DateTimeOffset atUtc)
    {
        ValidateLiquid(liquidAccount, ledgerId);
        ValidateLiability(liabilityAccount, ledgerId);
        EnsureCurrency(currencyCode, liquidAccount, liabilityAccount);

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);
        entry.AddLine(Guid.CreateVersion7(), liabilityAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        entry.AddLine(Guid.CreateVersion7(), liquidAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
        entry.Post(actor, atUtc);

        return new SimpleLedgerPosting.Result(
            entry,
            LedgerTransactionKind.Transfer,
            liquidAccount.Id,
            liabilityAccount.Id,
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
            throw new ArgumentException("Account is not a liquid user account (LED-01).");

        if (account.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");
    }

    private static void ValidateLiability(Account account, Guid ledgerId)
    {
        if (account.LedgerId != ledgerId)
            throw new ArgumentException("Account belongs to a different ledger.");

        if (account.Type != AccountType.Liability)
            throw new ArgumentException("Account must be a liability account.");

        if (account.LiabilityKind is null)
            throw new ArgumentException("Account is not a classified credit/BNPL liability (LED-12).");

        if (account.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");
    }

    private static void ValidateIncomeExpense(Account account, Guid ledgerId, AccountType expected)
    {
        if (account.LedgerId != ledgerId)
            throw new ArgumentException("Account belongs to a different ledger.");

        if (account.Type != expected)
            throw new ArgumentException($"Account must be of type {expected}.");

        if (account.IsSystem)
            throw new ArgumentException("System accounts cannot be used for user transactions.");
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