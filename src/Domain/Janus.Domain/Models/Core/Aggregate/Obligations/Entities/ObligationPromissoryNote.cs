using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Promissory-note details (1:1 with root).</summary>
public sealed class ObligationPromissoryNote : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationPromissoryNote() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId => Id;

    /// <summary>Maturity date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Face amount in obligation currency.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Counterparty name (drawer or holder).</summary>
    public string CounterpartyName { get; private set; } = null!;

    /// <summary>Optional serial printed on the note.</summary>
    public string? SerialNumber { get; private set; }

    /// <summary>Payable status when direction is payable.</summary>
    public PayablePromissoryNoteStatus? PayableStatus { get; private set; }

    /// <summary>Receivable status when direction is receivable.</summary>
    public ReceivablePromissoryNoteStatus? ReceivableStatus { get; private set; }

    /// <summary>Settlement date when collected or settled.</summary>
    public DateOnly? SettledOn { get; private set; }

    /// <summary>Posted journal when settled.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when settled.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates payable note in draft.</summary>
    public static ObligationPromissoryNote CreatePayableDraft(
        Guid obligationId,
        Guid ledgerId,
        DateOnly dueOn,
        decimal amount,
        string counterpartyName,
        string? serialNumber = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var note = CreateCore(obligationId, ledgerId, dueOn, amount, counterpartyName, serialNumber, createdBy, occurredAtUtc);
        note.PayableStatus = PayablePromissoryNoteStatus.Draft;
        return note;
    }

    /// <summary>Creates receivable note in received status.</summary>
    public static ObligationPromissoryNote CreateReceivable(
        Guid obligationId,
        Guid ledgerId,
        DateOnly dueOn,
        decimal amount,
        string counterpartyName,
        string? serialNumber = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var note = CreateCore(obligationId, ledgerId, dueOn, amount, counterpartyName, serialNumber, createdBy, occurredAtUtc);
        note.ReceivableStatus = ReceivablePromissoryNoteStatus.Received;
        return note;
    }

    internal void TransitionPayable(PayablePromissoryNoteStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (PayableStatus is null)
            throw new InvalidOperationException("Not a payable promissory note.");

        if (!PayablePromissoryNoteStateMachine.CanTransition(PayableStatus.Value, target))
            throw new InvalidOperationException($"Cannot transition payable note from {PayableStatus} to {target}.");

        PayableStatus = target;
        RecordEdited(occurredAtUtc);
    }

    internal void TransitionReceivable(ReceivablePromissoryNoteStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (ReceivableStatus is null)
            throw new InvalidOperationException("Not a receivable promissory note.");

        if (!ReceivablePromissoryNoteStateMachine.CanTransition(ReceivableStatus.Value, target))
            throw new InvalidOperationException($"Cannot transition receivable note from {ReceivableStatus} to {target}.");

        ReceivableStatus = target;
        RecordEdited(occurredAtUtc);
    }

    internal void RecordSettlement(
        DateOnly settledOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        bool payable,
        DateTimeOffset occurredAtUtc = default)
    {
        if (payable)
            TransitionPayable(PayablePromissoryNoteStatus.Settled, occurredAtUtc);
        else
            TransitionReceivable(ReceivablePromissoryNoteStatus.Collected, occurredAtUtc);

        SettledOn = settledOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationPromissoryNoteDeletedEvent(LedgerId, ObligationId, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        if (_domainEvents.Count == 0)
            return [];

        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private static ObligationPromissoryNote CreateCore(
        Guid obligationId,
        Guid ledgerId,
        DateOnly dueOn,
        decimal amount,
        string counterpartyName,
        string? serialNumber,
        ulong? createdBy,
        DateTimeOffset occurredAtUtc)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(counterpartyName))
            throw new ArgumentException("Counterparty is required.", nameof(counterpartyName));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var note = new ObligationPromissoryNote(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            DueOn = dueOn,
            Amount = amount,
            CounterpartyName = counterpartyName.Trim(),
            SerialNumber = NormalizeOptional(serialNumber),
        };

        note._domainEvents.Add(new ObligationPromissoryNoteCreatedEvent(ledgerId, obligationId, dueOn, amount, at));
        return note;
    }

    private void RecordEdited(DateTimeOffset occurredAtUtc)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        _domainEvents.Add(new ObligationPromissoryNoteEditedEvent(LedgerId, ObligationId, at));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private ObligationPromissoryNote(Guid id, ulong? createdBy) : base(id, createdBy) { }
}