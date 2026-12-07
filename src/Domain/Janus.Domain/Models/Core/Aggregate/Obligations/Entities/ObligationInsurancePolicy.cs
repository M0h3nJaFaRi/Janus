using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Insurance policy premium details (1:1).</summary>
public sealed class ObligationInsurancePolicy : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationInsurancePolicy() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId => Id;

    /// <summary>Insurer name.</summary>
    public string InsurerName { get; private set; } = null!;

    /// <summary>Policy number.</summary>
    public string PolicyNumber { get; private set; } = null!;

    /// <summary>Coverage end date.</summary>
    public DateOnly CoverageEndsOn { get; private set; }

    /// <summary>Premium due date.</summary>
    public DateOnly PremiumDueOn { get; private set; }

    /// <summary>Premium amount in obligation currency.</summary>
    public decimal PremiumAmount { get; private set; }

    /// <summary>Current policy status.</summary>
    public InsurancePolicyStatus Status { get; private set; }

    /// <summary>Date when premium paid.</summary>
    public DateOnly? PaidOn { get; private set; }

    /// <summary>Date when coverage expired or policy lapsed.</summary>
    public DateOnly? ClosedOn { get; private set; }

    /// <summary>Posted journal when premium paid.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Ledger transaction facade when premium paid.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates policy in force.</summary>
    public static ObligationInsurancePolicy CreateInForce(
        Guid obligationId,
        Guid ledgerId,
        string insurerName,
        string policyNumber,
        DateOnly coverageEndsOn,
        DateOnly premiumDueOn,
        decimal premiumAmount,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (string.IsNullOrWhiteSpace(insurerName))
            throw new ArgumentException("Insurer is required.", nameof(insurerName));

        if (string.IsNullOrWhiteSpace(policyNumber))
            throw new ArgumentException("Policy number is required.", nameof(policyNumber));

        if (premiumAmount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(premiumAmount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var policy = new ObligationInsurancePolicy(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            InsurerName = insurerName.Trim(),
            PolicyNumber = policyNumber.Trim(),
            CoverageEndsOn = coverageEndsOn,
            PremiumDueOn = premiumDueOn,
            PremiumAmount = premiumAmount,
            Status = InsurancePolicyStatus.InForce,
        };

        policy._domainEvents.Add(new ObligationInsurancePolicyCreatedEvent(ledgerId, obligationId, premiumDueOn, premiumAmount, at));
        return policy;
    }

    internal void TransitionTo(InsurancePolicyStatus target, DateOnly? closedOn = null, DateTimeOffset occurredAtUtc = default)
    {
        if (!InsurancePolicyStateMachine.CanTransition(Status, target))
            throw new InvalidOperationException($"Cannot transition insurance policy from {Status} to {target}.");

        Status = target;
        if (closedOn is not null)
            ClosedOn = closedOn;

        RecordEdited(occurredAtUtc);
    }

    internal void RecordPremiumPayment(
        DateOnly paidOn,
        Guid journalEntryId,
        Guid ledgerTransactionId,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Status == InsurancePolicyStatus.InForce)
            TransitionTo(InsurancePolicyStatus.PremiumDue, closedOn: null, occurredAtUtc);

        if (Status != InsurancePolicyStatus.PremiumDue)
            throw new InvalidOperationException($"Cannot pay insurance premium in status {Status}.");

        TransitionTo(InsurancePolicyStatus.Paid, closedOn: null, occurredAtUtc);
        PaidOn = paidOn;
        JournalEntryId = journalEntryId;
        LedgerTransactionId = ledgerTransactionId;
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationInsurancePolicyDeletedEvent(LedgerId, ObligationId, at));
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
        _domainEvents.Add(new ObligationInsurancePolicyEditedEvent(LedgerId, ObligationId, at));
    }

    private ObligationInsurancePolicy(Guid id, ulong? createdBy) : base(id, createdBy) { }
}