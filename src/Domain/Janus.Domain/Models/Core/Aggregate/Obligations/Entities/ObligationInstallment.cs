using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>One scheduled payment line on an installment plan obligation.</summary>
public sealed class ObligationInstallment : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationInstallment() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId { get; private set; }

    /// <summary>1-based sequence within the plan.</summary>
    public int SequenceNumber { get; private set; }

    /// <summary>Scheduled civil due date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Installment amount in obligation currency.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Current lifecycle status.</summary>
    public InstallmentStatus Status { get; private set; }

    /// <summary>Civil date when settlement was recorded.</summary>
    public DateOnly? PaidOn { get; private set; }

    /// <summary>Posted journal entry when settled.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when settled.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates a new scheduled installment line.</summary>
    public static ObligationInstallment CreateScheduled(
        Guid id,
        Guid ledgerId,
        Guid obligationId,
        int sequenceNumber,
        DateOnly dueOn,
        decimal amount,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (sequenceNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber));

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var line = new ObligationInstallment(id, createdBy)
        {
            LedgerId = ledgerId,
            ObligationId = obligationId,
            SequenceNumber = sequenceNumber,
            DueOn = dueOn,
            Amount = amount,
            Status = InstallmentStatus.Scheduled,
        };

        line._domainEvents.Add(new ObligationInstallmentCreatedEvent(ledgerId, obligationId, id, sequenceNumber, dueOn, amount, at));
        return line;
    }

    /// <summary>Transitions status when allowed by the state machine.</summary>
    internal void TransitionTo(InstallmentStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (!InstallmentObligationStateMachine.CanTransition(Status, target))
            throw new InvalidOperationException($"Cannot transition installment from {Status} to {target}.");

        Status = target;
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        _domainEvents.Add(new ObligationInstallmentEditedEvent(LedgerId, ObligationId, Id, at));
    }

    /// <summary>Records settlement with ledger links.</summary>
    internal void RecordSettlement(
        InstallmentStatus terminalStatus,
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default)
    {
        if (terminalStatus is not (InstallmentStatus.Paid or InstallmentStatus.Prepaid))
            throw new ArgumentException("Settlement must target Paid or Prepaid.", nameof(terminalStatus));

        TransitionTo(terminalStatus, occurredAtUtc);
        PaidOn = paidOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    /// <summary>Soft-deletes the installment line.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new ObligationInstallmentDeletedEvent(LedgerId, ObligationId, Id, at));
    }

    /// <summary>Collects entity events for the parent aggregate dispatcher.</summary>
    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        if (_domainEvents.Count == 0)
            return [];

        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private ObligationInstallment(Guid id, ulong? createdBy) : base(id, createdBy) { }
}