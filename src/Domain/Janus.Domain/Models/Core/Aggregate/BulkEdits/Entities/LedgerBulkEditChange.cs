using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.BulkEdits.Entities;

/// <summary>Per-transaction snapshot before a bulk edit (LED-15).</summary>
public sealed class LedgerBulkEditChange : Entity<Guid>, ILedgerScoped
{
    private LedgerBulkEditChange() { }

    public Guid LedgerId { get; private set; }

    public Guid SessionId { get; private set; }

    public Guid LedgerTransactionId { get; private set; }

  /// <summary>JSON snapshot of memo, splits, and tag ids before the edit.</summary>
    public string BeforeStateJson { get; private set; } = null!;

    public static LedgerBulkEditChange Create(
        Guid id,
        Guid ledgerId,
        Guid sessionId,
        Guid ledgerTransactionId,
        string beforeStateJson,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(beforeStateJson);

        return new LedgerBulkEditChange(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetSessionId(sessionId)
            .SetLedgerTransactionId(ledgerTransactionId)
            .SetBeforeStateJson(beforeStateJson);
    }

    internal LedgerBulkEditChange SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerBulkEditChange SetSessionId(Guid sessionId)
    {
        SessionId = sessionId;
        return this;
    }

    internal LedgerBulkEditChange SetLedgerTransactionId(Guid ledgerTransactionId)
    {
        LedgerTransactionId = ledgerTransactionId;
        return this;
    }

    internal LedgerBulkEditChange SetBeforeStateJson(string beforeStateJson)
    {
        BeforeStateJson = beforeStateJson;
        return this;
    }

    private LedgerBulkEditChange(Guid id, ulong? createdBy) : base(id, createdBy) { }
}