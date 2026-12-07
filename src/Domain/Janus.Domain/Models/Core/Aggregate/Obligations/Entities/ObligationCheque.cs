using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Cheque details for issued or received cheque obligations (1:1 with root).</summary>
public sealed class ObligationCheque : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationCheque() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation (same identifier as <see cref="Entity{Guid}.Id"/>).</summary>
    public Guid ObligationId => Id;

    /// <summary>Parent specialization; drives status interpretation.</summary>
    public ObligationKind Kind { get; private set; }

    /// <summary>Cheque due / maturity date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Face amount in obligation currency.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Optional Iranian Sayad identifier.</summary>
    public string? SayadId { get; private set; }

    /// <summary>Drawer or payee bank name.</summary>
    public string? BankName { get; private set; }

    /// <summary>Printed cheque serial on the leaf.</summary>
    public string? ChequeNumber { get; private set; }

    /// <summary>Source cheque book when issued from a book (OBL-06).</summary>
    public Guid? ChequeBookId { get; private set; }

    /// <summary>Source leaf when issued from a book.</summary>
    public Guid? ChequeLeafId { get; private set; }

    /// <summary>Issued-cheque status when <see cref="Kind"/> is <see cref="ObligationKind.IssuedCheque"/>.</summary>
    public IssuedChequeStatus? IssuedStatus { get; private set; }

    /// <summary>Received-cheque status when <see cref="Kind"/> is <see cref="ObligationKind.ReceivedCheque"/>.</summary>
    public ReceivedChequeStatus? ReceivedStatus { get; private set; }

    /// <summary>Civil date when cleared.</summary>
    public DateOnly? ClearedOn { get; private set; }

    /// <summary>Posted journal when cleared.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when cleared.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates issued-cheque details in draft.</summary>
    public static ObligationCheque CreateIssuedDraft(
        Guid obligationId,
        Guid ledgerId,
        DateOnly dueOn,
        decimal amount,
        string? sayadId = null,
        string? bankName = null,
        string? chequeNumber = null,
        Guid? chequeBookId = null,
        Guid? chequeLeafId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (chequeLeafId.HasValue && !chequeBookId.HasValue)
            throw new ArgumentException("Cheque book id is required when a leaf is specified.", nameof(chequeBookId));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var cheque = new ObligationCheque(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            Kind = ObligationKind.IssuedCheque,
            DueOn = dueOn,
            Amount = amount,
            SayadId = NormalizeOptional(sayadId),
            BankName = NormalizeOptional(bankName),
            ChequeNumber = NormalizeOptional(chequeNumber),
            ChequeBookId = chequeBookId,
            ChequeLeafId = chequeLeafId,
            IssuedStatus = IssuedChequeStatus.Draft,
        };

        cheque._domainEvents.Add(new ObligationChequeCreatedEvent(ledgerId, obligationId, dueOn, amount, at));
        return cheque;
    }

    /// <summary>Creates received-cheque details in received status.</summary>
    public static ObligationCheque CreateReceived(
        Guid obligationId,
        Guid ledgerId,
        DateOnly dueOn,
        decimal amount,
        string? sayadId = null,
        string? bankName = null,
        string? chequeNumber = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var cheque = new ObligationCheque(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            Kind = ObligationKind.ReceivedCheque,
            DueOn = dueOn,
            Amount = amount,
            SayadId = NormalizeOptional(sayadId),
            BankName = NormalizeOptional(bankName),
            ChequeNumber = NormalizeOptional(chequeNumber),
            ReceivedStatus = ReceivedChequeStatus.Received,
        };

        cheque._domainEvents.Add(new ObligationChequeCreatedEvent(ledgerId, obligationId, dueOn, amount, at));
        return cheque;
    }

    /// <summary>Transitions issued-cheque status when allowed.</summary>
    internal void TransitionIssued(IssuedChequeStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (Kind != ObligationKind.IssuedCheque || IssuedStatus is null)
            throw new InvalidOperationException("Not an issued cheque obligation.");

        if (!IssuedChequeStateMachine.CanTransition(IssuedStatus.Value, target))
            throw new InvalidOperationException($"Cannot transition issued cheque from {IssuedStatus} to {target}.");

        IssuedStatus = target;
        RecordEdited(occurredAtUtc);
    }

    /// <summary>Transitions received-cheque status when allowed.</summary>
    internal void TransitionReceived(ReceivedChequeStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (Kind != ObligationKind.ReceivedCheque || ReceivedStatus is null)
            throw new InvalidOperationException("Not a received cheque obligation.");

        if (!ReceivedChequeStateMachine.CanTransition(ReceivedStatus.Value, target))
            throw new InvalidOperationException($"Cannot transition received cheque from {ReceivedStatus} to {target}.");

        ReceivedStatus = target;
        RecordEdited(occurredAtUtc);
    }

    /// <summary>Records clearance with ledger artifact links.</summary>
    internal void RecordClearance(
        DateOnly clearedOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Kind == ObligationKind.IssuedCheque)
            TransitionIssued(IssuedChequeStatus.Cleared, occurredAtUtc);
        else if (Kind == ObligationKind.ReceivedCheque)
            TransitionReceived(ReceivedChequeStatus.Cleared, occurredAtUtc);
        else
            throw new InvalidOperationException("Cheque kind does not support clearance.");

        ClearedOn = clearedOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    /// <summary>Collects entity events for the parent aggregate dispatcher.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationChequeDeletedEvent(LedgerId, ObligationId, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        if (_domainEvents.Count == 0)
            return [];

        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private void RecordEdited(DateTimeOffset occurredAtUtc)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        _domainEvents.Add(new ObligationChequeEditedEvent(LedgerId, ObligationId, at));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private ObligationCheque(Guid id, ulong? createdBy) : base(id, createdBy) { }
}