using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Associates a tag with a ledger transaction (LED-05).
/// </summary>
public sealed class LedgerTransactionTagLink : Entity<Guid>, ILedgerScoped
{
    private LedgerTransactionTagLink() { }

    public Guid LedgerId { get; private set; }

    public Guid LedgerTransactionId { get; private set; }

    public Guid TagId { get; private set; }

    public static LedgerTransactionTagLink Create(
        Guid id,
        Guid ledgerId,
        Guid ledgerTransactionId,
        Guid tagId,
        ulong? createdBy = null) =>
        new(id, createdBy)
        {
            LedgerId = ledgerId,
            LedgerTransactionId = ledgerTransactionId,
            TagId = tagId,
        };

    private LedgerTransactionTagLink(Guid id, ulong? createdBy) : base(id, createdBy) { }
}