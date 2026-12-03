using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.JournalEntries;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Builds and posts journal entries for simple ledger flows (M1 B1).
/// </summary>
public static class SimpleLedgerPosting
{
  /// <summary>Posted journal plus metadata needed for the transaction facade.</summary>
  public sealed record Result(
    JournalEntry Entry,
    LedgerTransactionKind Kind,
    ulong PrimaryAccountId,
    ulong CounterAccountId,
    decimal Amount,
    string CurrencyCode);

  public static Result PostIncome(
    Guid journalEntryId,
    Guid ledgerId,
    Account liquidAccount,
    Account incomeAccount,
    decimal amount,
    string currencyCode,
    DateOnly occurredOn,
    string? memo,
    ulong? actor,
    DateTimeOffset atUtc)
  {
    ValidateLiquid(liquidAccount, ledgerId);
    ValidateIncomeExpense(incomeAccount, ledgerId, AccountType.Income);
    EnsureCurrency(currencyCode, liquidAccount, incomeAccount);

    var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);
    entry.AddLine(Guid.CreateVersion7(), liquidAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
    entry.AddLine(Guid.CreateVersion7(), incomeAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
    entry.Post(actor, atUtc);

    return new Result(entry, LedgerTransactionKind.Income, liquidAccount.Id, incomeAccount.Id, amount, currencyCode.Trim().ToUpperInvariant());
  }

  public static Result PostExpense(
    Guid journalEntryId,
    Guid ledgerId,
    Account liquidAccount,
    Account expenseAccount,
    decimal amount,
    string currencyCode,
    DateOnly occurredOn,
    string? memo,
    ulong? actor,
    DateTimeOffset atUtc)
  {
    ValidateLiquid(liquidAccount, ledgerId);
    ValidateIncomeExpense(expenseAccount, ledgerId, AccountType.Expense);
    EnsureCurrency(currencyCode, liquidAccount, expenseAccount);

    var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);
    entry.AddLine(Guid.CreateVersion7(), expenseAccount.Id, amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
    entry.AddLine(Guid.CreateVersion7(), liquidAccount.Id, -amount, currencyCode, createdBy: actor, occurredAtUtc: atUtc);
    entry.Post(actor, atUtc);

    return new Result(entry, LedgerTransactionKind.Expense, liquidAccount.Id, expenseAccount.Id, amount, currencyCode.Trim().ToUpperInvariant());
  }

  public static Result PostTransfer(
    Guid journalEntryId,
    Guid ledgerId,
    string ledgerBaseCurrency,
    Account fromAccount,
    Account toAccount,
    decimal amount,
    string amountCurrencyCode,
    decimal? exchangeRate,
    DateOnly occurredOn,
    string? memo,
    ulong? actor,
    DateTimeOffset atUtc)
  {
    ValidateLiquid(fromAccount, ledgerId);
    ValidateLiquid(toAccount, ledgerId);

    if (amount <= 0m)
      throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

    var currency = amountCurrencyCode.Trim().ToUpperInvariant();
    var entry = JournalEntry.CreateDraft(journalEntryId, ledgerId, occurredOn, memo, actor, atUtc);

    var fromCurrency = fromAccount.CurrencyCode;
    var toCurrency = toAccount.CurrencyCode;

    if (string.Equals(fromCurrency, toCurrency, StringComparison.Ordinal))
    {
      if (!string.Equals(currency, fromCurrency, StringComparison.Ordinal))
        throw new ArgumentException("Amount currency must match account currency for same-currency transfer.");

      entry.AddLine(Guid.CreateVersion7(), fromAccount.Id, -amount, currency, createdBy: actor, occurredAtUtc: atUtc);
      entry.AddLine(Guid.CreateVersion7(), toAccount.Id, amount, currency, createdBy: actor, occurredAtUtc: atUtc);
    }
    else
    {
      if (exchangeRate is null or <= 0m)
        throw new ArgumentException("Exchange rate is required for cross-currency transfer.", nameof(exchangeRate));

      var rate = exchangeRate.Value;
      decimal fromSigned;
      decimal toSigned;
      decimal? fromFunctional;
      decimal? toFunctional;

      if (string.Equals(currency, fromCurrency, StringComparison.Ordinal))
      {
        fromSigned = -amount;
        var toAmount = CrossCurrencyConversion.ConvertBaseToQuote(amount, rate);
        toSigned = toAmount;
        fromFunctional = CrossCurrencyConversion.ToFunctionalAmount(fromSigned, fromCurrency, ledgerBaseCurrency, fromCurrency, toCurrency, rate);
        toFunctional = CrossCurrencyConversion.ToFunctionalAmount(toSigned, toCurrency, ledgerBaseCurrency, fromCurrency, toCurrency, rate);
        entry.AddLine(Guid.CreateVersion7(), fromAccount.Id, fromSigned, fromCurrency, fromFunctional, rate, createdBy: actor, occurredAtUtc: atUtc);
        entry.AddLine(Guid.CreateVersion7(), toAccount.Id, toSigned, toCurrency, toFunctional, rate, createdBy: actor, occurredAtUtc: atUtc);
      }
      else if (string.Equals(currency, toCurrency, StringComparison.Ordinal))
      {
        toSigned = amount;
        var fromAmount = CrossCurrencyConversion.ConvertQuoteToBase(amount, rate);
        fromSigned = -fromAmount;
        fromFunctional = CrossCurrencyConversion.ToFunctionalAmount(fromSigned, fromCurrency, ledgerBaseCurrency, fromCurrency, toCurrency, rate);
        toFunctional = CrossCurrencyConversion.ToFunctionalAmount(toSigned, toCurrency, ledgerBaseCurrency, fromCurrency, toCurrency, rate);
        entry.AddLine(Guid.CreateVersion7(), fromAccount.Id, fromSigned, fromCurrency, fromFunctional, rate, createdBy: actor, occurredAtUtc: atUtc);
        entry.AddLine(Guid.CreateVersion7(), toAccount.Id, toSigned, toCurrency, toFunctional, rate, createdBy: actor, occurredAtUtc: atUtc);
      }
      else
      {
        throw new ArgumentException("Amount currency must match either source or destination account for cross-currency transfer.");
      }
    }

    entry.Post(actor, atUtc);
    return new Result(entry, LedgerTransactionKind.Transfer, fromAccount.Id, toAccount.Id, amount, currency);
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