using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Facade over a posted journal entry for day-to-day income, expense, and transfer (LED-02, LED-03).
/// </summary>
public sealed class LedgerTransaction : AggregateRoot<Guid>, ILedgerScoped
{
  private LedgerTransaction() { }

  /// <summary>Ledger tenant.</summary>
  public Guid LedgerId { get; private set; }

  /// <summary>Income, expense, or transfer.</summary>
  public LedgerTransactionKind Kind { get; private set; }

  /// <summary>Underlying double-entry journal entry (immutable once posted).</summary>
  public Guid JournalEntryId { get; private set; }

  /// <summary>Business date (Jalali calendar is a presentation concern; stored as civil <see cref="DateOnly"/>).</summary>
  public DateOnly OccurredOn { get; private set; }

  /// <summary>Positive user-facing amount in <see cref="CurrencyCode"/>.</summary>
  public decimal Amount { get; private set; }

  /// <summary>ISO 4217 code for <see cref="Amount"/>.</summary>
  public string CurrencyCode { get; private set; } = null!;

  /// <summary>Liquid asset account (destination for income, source for expense, source for transfer).</summary>
  public ulong PrimaryAccountId { get; private set; }

  /// <summary>Income/expense account or transfer destination.</summary>
  public ulong CounterAccountId { get; private set; }

  /// <summary>Optional user memo.</summary>
  public string? Memo { get; private set; }

  /// <summary>
  /// Creates a facade row after journal posting (factory does not post; caller supplies ids).
  /// </summary>
  public static LedgerTransaction Create(
    Guid id,
    Guid ledgerId,
    LedgerTransactionKind kind,
    Guid journalEntryId,
    DateOnly occurredOn,
    decimal amount,
    string currencyCode,
    ulong primaryAccountId,
    ulong counterAccountId,
    string? memo,
    ulong? createdBy = null)
  {
    if (amount <= 0m)
      throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

    ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

    var transaction = new LedgerTransaction(id, createdBy)
    {
      LedgerId = ledgerId,
      Kind = kind,
      JournalEntryId = journalEntryId,
      OccurredOn = occurredOn,
      Amount = amount,
      CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
      PrimaryAccountId = primaryAccountId,
      CounterAccountId = counterAccountId,
      Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
    };

    return transaction;
  }

  private LedgerTransaction(Guid id, ulong? createdBy) : base(id, createdBy) { }
}