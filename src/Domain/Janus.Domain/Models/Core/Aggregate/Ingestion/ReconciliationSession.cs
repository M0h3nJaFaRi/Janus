using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Entities;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Events;
namespace Janus.Domain.Models.Core.Aggregate.Ingestion;

/// <summary>Bank reconciliation session for a liquid account (ING-05).</summary>
public sealed class ReconciliationSession : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<ReconciliationSessionLine> _lines;

    private ReconciliationSession()
    {
        _lines = new DomainCollection<ReconciliationSessionLine>();
        CurrencyCode = null!;
    }

    public Guid LedgerId { get; private set; }

    public ulong LiquidAccountId { get; private set; }

    public DateOnly StatementEndingOn { get; private set; }

    public decimal StatementEndingBalance { get; private set; }

    public string CurrencyCode { get; private set; }

    public ReconciliationSessionStatus Status { get; private set; }

    public IReadOnlyList<ReconciliationSessionLine> Lines => _lines;

    public static ReconciliationSession Open(
        Guid id,
        Guid ledgerId,
        ulong liquidAccountId,
        DateOnly statementEndingOn,
        decimal statementEndingBalance,
        string currencyCode,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var session = new ReconciliationSession(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetLiquidAccountId(liquidAccountId)
            .SetStatementEndingOn(statementEndingOn)
            .SetStatementEndingBalance(statementEndingBalance)
            .SetCurrencyCode(currencyCode)
            .SetStatus(ReconciliationSessionStatus.Open);

        session.RaiseDomainEvent(new ReconciliationSessionCreatedEvent(ledgerId, id, at));
        return session;
    }

    public ReconciliationSessionLine MarkCleared(
        Guid lineId,
        Guid ledgerTransactionId,
        DateOnly clearedOn,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var line = _lines.FirstOrDefault(l => l.LedgerTransactionId == ledgerTransactionId);
        if (line is null)
        {
            line = ReconciliationSessionLine.Create(lineId, LedgerId, Id, ledgerTransactionId, true, clearedOn, modifiedBy);
            _lines.Add(line);
        }
        else
        {
            line.SetCleared(clearedOn, modifiedBy);
        }

        Touch(modifiedBy);
        RaiseDomainEvent(new ReconciliationSessionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
        return line;
    }

    public void Close(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        SetStatus(ReconciliationSessionStatus.Closed);
        Touch(modifiedBy);
        RaiseDomainEvent(new ReconciliationSessionEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    public decimal ComputeClearedBalance(IReadOnlyDictionary<Guid, decimal> signedAmountByTransactionId)
    {
        decimal total = 0m;
        foreach (var line in _lines.Where(l => l.IsCleared))
        {
            if (signedAmountByTransactionId.TryGetValue(line.LedgerTransactionId, out var signed))
                total += signed;
        }

        return total;
    }

    public decimal ComputeDifference(decimal clearedLedgerBalance) => StatementEndingBalance - clearedLedgerBalance;

    internal ReconciliationSession SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }
    internal ReconciliationSession SetLiquidAccountId(ulong id) { LiquidAccountId = id; return this; }
    internal ReconciliationSession SetStatementEndingOn(DateOnly on) { StatementEndingOn = on; return this; }
    internal ReconciliationSession SetStatementEndingBalance(decimal balance) { StatementEndingBalance = balance; return this; }
    internal ReconciliationSession SetCurrencyCode(string code) { CurrencyCode = code.Trim().ToUpperInvariant(); return this; }
    internal ReconciliationSession SetStatus(ReconciliationSessionStatus status) { Status = status; return this; }

    private ReconciliationSession(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _lines = new DomainCollection<ReconciliationSessionLine>();
        CurrencyCode = null!;
    }
}