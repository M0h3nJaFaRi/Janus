using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Entities;
using Janus.Domain.Models.Core.Aggregate.ExpenseShares.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares;

/// <summary>Shared expense split among ledger counterparties (CPT-04).</summary>
public sealed class LedgerExpenseShare : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly List<ExpenseShareParticipant> _participants = [];

    private LedgerExpenseShare() { }

    public Guid LedgerId { get; private set; }

    public string Title { get; private set; } = null!;

    public Money TotalAmount { get; private set; } = null!;

    public Guid PaidByCounterpartyId { get; private set; }

    public DateOnly ExpenseOn { get; private set; }

    public bool IsSettled { get; private set; }

    public IReadOnlyCollection<ExpenseShareParticipant> Participants => _participants.AsReadOnly();

    public static LedgerExpenseShare Create(
        Guid id,
        Guid ledgerId,
        string title,
        Money totalAmount,
        Guid paidByCounterpartyId,
        DateOnly expenseOn,
        IReadOnlyList<ExpenseShareParticipant> participants,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(participants);
        if (participants.Count < 2)
            throw new InvalidOperationException("At least two participants are required.");

        if (participants.All(p => p.CounterpartyId != paidByCounterpartyId))
            throw new InvalidOperationException("Payer must be included in participants.");

        var distinct = participants.Select(p => p.CounterpartyId).Distinct().Count();
        if (distinct != participants.Count)
            throw new InvalidOperationException("Duplicate participants are not allowed.");

        var owedSum = participants.Sum(p => p.OwedAmount.Amount);
        if (owedSum != totalAmount.Amount)
            throw new InvalidOperationException("Participant owed amounts must sum to the expense total.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = new LedgerExpenseShare(id, createdBy)
        {
            LedgerId = ledgerId,
            Title = title.Trim(),
            TotalAmount = totalAmount,
            PaidByCounterpartyId = paidByCounterpartyId,
            ExpenseOn = expenseOn,
            IsSettled = false,
        };

        row._participants.AddRange(participants);
        row.RaiseDomainEvent(new LedgerExpenseShareCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    public void MarkSettled(ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (IsSettled)
            return;

        IsSettled = true;
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerExpenseShareSettledEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private LedgerExpenseShare(Guid id, ulong? createdBy) : base(id, createdBy) { }
}