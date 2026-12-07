using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Recurring subscription billing details (1:1).</summary>
public sealed class ObligationSubscription : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationSubscription() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId => Id;

    /// <summary>Service provider or product name.</summary>
    public string ProviderName { get; private set; } = null!;

    /// <summary>Days between billing cycles (forecast hint).</summary>
    public ushort BillingIntervalDays { get; private set; }

    /// <summary>Current period due date.</summary>
    public DateOnly DueOn { get; private set; }

    /// <summary>Recurring amount in obligation currency.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Current subscription status.</summary>
    public SubscriptionStatus Status { get; private set; }

    /// <summary>Date when current period paid.</summary>
    public DateOnly? PaidOn { get; private set; }

    /// <summary>Posted journal when paid.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when paid.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates subscription in active status.</summary>
    public static ObligationSubscription CreateActive(
        Guid obligationId,
        Guid ledgerId,
        string providerName,
        ushort billingIntervalDays,
        DateOnly dueOn,
        decimal amount,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (string.IsNullOrWhiteSpace(providerName))
            throw new ArgumentException("Provider is required.", nameof(providerName));

        if (billingIntervalDays == 0)
            throw new ArgumentOutOfRangeException(nameof(billingIntervalDays));

        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var subscription = new ObligationSubscription(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            ProviderName = providerName.Trim(),
            BillingIntervalDays = billingIntervalDays,
            DueOn = dueOn,
            Amount = amount,
            Status = SubscriptionStatus.Active,
        };

        subscription._domainEvents.Add(new ObligationSubscriptionCreatedEvent(ledgerId, obligationId, dueOn, amount, at));
        return subscription;
    }

    internal void TransitionTo(SubscriptionStatus target, DateTimeOffset occurredAtUtc = default)
    {
        if (!SubscriptionStateMachine.CanTransition(Status, target))
            throw new InvalidOperationException($"Cannot transition subscription from {Status} to {target}.");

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
        TransitionTo(SubscriptionStatus.Paid, occurredAtUtc);
        PaidOn = paidOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationSubscriptionDeletedEvent(LedgerId, ObligationId, at));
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
        if (Status is SubscriptionStatus.BillingDue or SubscriptionStatus.Overdue)
            return;

        if (Status == SubscriptionStatus.Active)
        {
            TransitionTo(SubscriptionStatus.BillingDue, occurredAtUtc);
            return;
        }

        throw new InvalidOperationException($"Cannot pay subscription in status {Status}.");
    }

    private void RecordEdited(DateTimeOffset occurredAtUtc)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        _domainEvents.Add(new ObligationSubscriptionEditedEvent(LedgerId, ObligationId, at));
    }

    private ObligationSubscription(Guid id, ulong? createdBy) : base(id, createdBy) { }
}