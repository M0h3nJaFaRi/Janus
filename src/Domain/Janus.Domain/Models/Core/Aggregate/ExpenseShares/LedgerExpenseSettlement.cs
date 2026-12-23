using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares;

/// <summary>Recorded transfer between counterparties from settle-up (CPT-04).</summary>
public sealed class LedgerExpenseSettlement : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerExpenseSettlement() { }

    public Guid LedgerId { get; private set; }

    public Guid FromCounterpartyId { get; private set; }

    public Guid ToCounterpartyId { get; private set; }

    public Money Amount { get; private set; } = null!;

    public DateOnly SettledOn { get; private set; }

    public string? Memo { get; private set; }

    public static LedgerExpenseSettlement Record(
        Guid id,
        Guid ledgerId,
        Guid fromCounterpartyId,
        Guid toCounterpartyId,
        Money amount,
        DateOnly settledOn,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (fromCounterpartyId == toCounterpartyId)
            throw new InvalidOperationException("Settlement requires distinct counterparties.");

        if (amount.Amount <= 0)
            throw new InvalidOperationException("Settlement amount must be positive.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = new LedgerExpenseSettlement(id, createdBy)
        {
            LedgerId = ledgerId,
            FromCounterpartyId = fromCounterpartyId,
            ToCounterpartyId = toCounterpartyId,
            Amount = amount,
            SettledOn = settledOn,
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
        };

        row.RaiseDomainEvent(new LedgerExpenseSettlementRecordedEvent(ledgerId, row.Id, at));
        return row;
    }

    private LedgerExpenseSettlement(Guid id, ulong? createdBy) : base(id, createdBy) { }
}