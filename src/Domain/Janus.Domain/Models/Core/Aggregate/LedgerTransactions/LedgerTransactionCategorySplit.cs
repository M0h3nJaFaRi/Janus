using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Category allocation line for a ledger transaction (LED-06).
/// </summary>
public sealed class LedgerTransactionCategorySplit : Entity<Guid>, ILedgerScoped
{
    private LedgerTransactionCategorySplit() { }

    public Guid LedgerId { get; private set; }

    public Guid LedgerTransactionId { get; private set; }

    public Guid CategoryId { get; private set; }

    /// <summary>Positive amount in transaction <see cref="LedgerTransaction.CurrencyCode"/>.</summary>
    public decimal Amount { get; private set; }

    public static LedgerTransactionCategorySplit Create(
        Guid id,
        Guid ledgerId,
        Guid ledgerTransactionId,
        Guid categoryId,
        decimal amount,
        ulong? createdBy = null)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        return new LedgerTransactionCategorySplit(id, createdBy)
        {
            LedgerId = ledgerId,
            LedgerTransactionId = ledgerTransactionId,
            CategoryId = categoryId,
            Amount = amount,
        };
    }

    private LedgerTransactionCategorySplit(Guid id, ulong? createdBy) : base(id, createdBy) { }
}