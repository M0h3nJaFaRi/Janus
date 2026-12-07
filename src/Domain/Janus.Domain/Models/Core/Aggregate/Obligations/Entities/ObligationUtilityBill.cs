using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Utility bill details with Iranian bill/payment identifiers (1:1).</summary>
public sealed class ObligationUtilityBill : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationUtilityBill() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId => Id;

    /// <summary>Utility provider name.</summary>
    public string ProviderName { get; private set; } = null!;

    /// <summary>Bill identifier (شناسه قبض).</summary>
    public string BillId { get; private set; } = null!;

    /// <summary>Payment identifier (شناسه پرداخت).</summary>
    public string PaymentId { get; private set; } = null!;

    /// <summary>Payment due date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Amount due in obligation currency.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Current bill status.</summary>
    public UtilityBillStatus Status { get; private set; }

    /// <summary>Date when paid.</summary>
    public DateOnly? PaidOn { get; private set; }

    /// <summary>Posted journal when paid.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when paid.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates bill in registered status.</summary>
    public static ObligationUtilityBill CreateRegistered(
        Guid obligationId,
        Guid ledgerId,
        string providerName,
        string billId,
        string paymentId,
        DateOnly dueOn,
        decimal amount,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ValidateIds(providerName, billId, paymentId, dueOn, amount);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var bill = new ObligationUtilityBill(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            ProviderName = providerName.Trim(),
            BillId = billId.Trim(),
            PaymentId = paymentId.Trim(),
            DueOn = dueOn,
            Amount = amount,
            Status = UtilityBillStatus.Registered,
        };

        bill._domainEvents.Add(new ObligationUtilityBillCreatedEvent(ledgerId, obligationId, dueOn, amount, at));
        return bill;
    }

    internal void TransitionTo(UtilityBillStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (!UtilityBillStateMachine.CanTransition(Status, target))
            throw new InvalidOperationException($"Cannot transition utility bill from {Status} to {target}.");

        Status = target;
        RecordEdited(occurredAtUtc);
    }

    internal void RecordPayment(
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default)
    {
        EnsurePayableStatus(occurredAtUtc);
        TransitionTo(UtilityBillStatus.Paid, occurredAtUtc);
        PaidOn = paidOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationUtilityBillDeletedEvent(LedgerId, ObligationId, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        if (_domainEvents.Count == 0)
            return [];

        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private void EnsurePayableStatus(DateTimeOffset occurredAtUtc)
    {
        if (Status is UtilityBillStatus.Due or UtilityBillStatus.Overdue)
            return;

        if (Status == UtilityBillStatus.Registered)
        {
            TransitionTo(UtilityBillStatus.Due, occurredAtUtc);
            return;
        }

        throw new InvalidOperationException($"Cannot pay utility bill in status {Status}.");
    }

    private void RecordEdited(DateTimeOffset occurredAtUtc)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        _domainEvents.Add(new ObligationUtilityBillEditedEvent(LedgerId, ObligationId, at));
    }

    private static void ValidateIds(string providerName, string billId, string paymentId, DateOnly dueOn, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(providerName))
            throw new ArgumentException("Provider is required.", nameof(providerName));

        if (string.IsNullOrWhiteSpace(billId))
            throw new ArgumentException("Bill ID is required.", nameof(billId));

        if (string.IsNullOrWhiteSpace(paymentId))
            throw new ArgumentException("Payment ID is required.", nameof(paymentId));

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));
    }

    private ObligationUtilityBill(Guid id, ulong? createdBy) : base(id, createdBy) { }
}