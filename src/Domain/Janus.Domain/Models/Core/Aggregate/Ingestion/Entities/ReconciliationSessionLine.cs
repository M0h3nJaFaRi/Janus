using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;

/// <summary>Cleared mark for a transaction within a reconciliation session.</summary>
public sealed class ReconciliationSessionLine : Entity<Guid>, ILedgerScoped
{
    private ReconciliationSessionLine() { }

    public Guid LedgerId { get; private set; }

    public Guid SessionId { get; private set; }

    public Guid LedgerTransactionId { get; private set; }

    public bool IsCleared { get; private set; }

    public DateOnly? ClearedOn { get; private set; }

    public static ReconciliationSessionLine Create(
        Guid id,
        Guid ledgerId,
        Guid sessionId,
        Guid ledgerTransactionId,
        bool isCleared,
        DateOnly? clearedOn,
        ulong? createdBy = null) =>
        new ReconciliationSessionLine(id, createdBy)
        {
            LedgerId = ledgerId,
            SessionId = sessionId,
            LedgerTransactionId = ledgerTransactionId,
            IsCleared = isCleared,
            ClearedOn = clearedOn,
        };

    public void SetCleared(DateOnly clearedOn, ulong? modifiedBy = null)
    {
        IsCleared = true;
        ClearedOn = clearedOn;
        Touch(modifiedBy);
    }

    public void ClearMark(ulong? modifiedBy = null)
    {
        IsCleared = false;
        ClearedOn = null;
        Touch(modifiedBy);
    }

    private ReconciliationSessionLine(Guid id, ulong? createdBy) : base(id, createdBy) { }
}