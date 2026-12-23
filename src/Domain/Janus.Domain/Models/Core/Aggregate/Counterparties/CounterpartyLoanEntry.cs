using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties;

/// <summary>Single receivable or payable movement for a counterparty (CPT-01).</summary>
public sealed class CounterpartyLoanEntry : AggregateRoot<Guid>, ILedgerScoped
{
    private CounterpartyLoanEntry() { }

    /// <summary>Ledger scope.</summary>
    public Guid LedgerId { get; private set; }

    /// <summary>Parent counterparty.</summary>
    public Guid CounterpartyId { get; private set; }

    /// <summary>Receivable vs payable open/settle kind.</summary>
    public CounterpartyLoanEntryKind Kind { get; private set; }

    /// <summary>Positive amount in the row currency.</summary>
    public Money Amount { get; private set; } = null!;

    /// <summary>Business date of the loan movement.</summary>
    public DateOnly OccurredOn { get; private set; }

    /// <summary>Optional note.</summary>
    public string? Memo { get; private set; }

    /// <summary>Linked journal transaction when posted to the main ledger (optional).</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Records a loan movement.</summary>
    public static CounterpartyLoanEntry Create(
        Guid id,
        Guid ledgerId,
        Guid counterpartyId,
        CounterpartyLoanEntryKind kind,
        Money amount,
        DateOnly occurredOn,
        string? memo = null,
        Guid? ledgerTransactionId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(amount);
        if (amount.Amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new CounterpartyLoanEntry(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetCounterpartyId(counterpartyId)
            .SetKind(kind)
            .SetAmount(amount)
            .SetOccurredOn(occurredOn)
            .SetMemo(memo)
            .SetLedgerTransactionId(ledgerTransactionId);

        row.RaiseDomainEvent(new CounterpartyLoanEntryCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    /// <summary>Updates memo or business date; amount and kind are immutable.</summary>
    public void UpdateDetails(
        DateOnly occurredOn,
        string? memo,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        SetOccurredOn(occurredOn);
        SetMemo(memo);
        Touch(modifiedBy);
        RaiseDomainEvent(new CounterpartyLoanEntryEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the entry.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new CounterpartyLoanEntryDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal CounterpartyLoanEntry SetLedgerId(Guid ledgerId) { LedgerId = ledgerId; return this; }
    internal CounterpartyLoanEntry SetCounterpartyId(Guid counterpartyId) { CounterpartyId = counterpartyId; return this; }
    internal CounterpartyLoanEntry SetKind(CounterpartyLoanEntryKind kind) { Kind = kind; return this; }
    internal CounterpartyLoanEntry SetAmount(Money amount) { Amount = amount; return this; }
    internal CounterpartyLoanEntry SetOccurredOn(DateOnly occurredOn) { OccurredOn = occurredOn; return this; }
    internal CounterpartyLoanEntry SetMemo(string? memo) { Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(); return this; }
    internal CounterpartyLoanEntry SetLedgerTransactionId(Guid? ledgerTransactionId) { LedgerTransactionId = ledgerTransactionId; return this; }

    private CounterpartyLoanEntry(Guid id, ulong? createdBy) : base(id, createdBy) { }
}