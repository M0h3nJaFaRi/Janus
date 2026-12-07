using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Obligations.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Obligations.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Entities;

/// <summary>Bank guarantee details (1:1 with root).</summary>
public sealed class ObligationBankGuarantee : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private ObligationBankGuarantee() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent obligation identifier.</summary>
    public Guid ObligationId => Id;

    /// <summary>Guarantee face amount.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Beneficiary of the guarantee.</summary>
    public string BeneficiaryName { get; private set; } = null!;

    /// <summary>Issuing bank name.</summary>
    public string IssuingBankName { get; private set; } = null!;

    /// <summary>Expiry date of the guarantee.</summary>
    public DateOnly ExpiresOn { get; private set; }

    /// <summary>Optional collateral description.</summary>
    public string? CollateralMemo { get; private set; }

    /// <summary>Current guarantee status.</summary>
    public BankGuaranteeStatus Status { get; private set; }

    /// <summary>Date when expired or released.</summary>
    public DateOnly? ClosedOn { get; private set; }

    /// <summary>Creates guarantee in issued status.</summary>
    public static ObligationBankGuarantee CreateIssued(
        Guid obligationId,
        Guid ledgerId,
        decimal amount,
        string beneficiaryName,
        string issuingBankName,
        DateOnly expiresOn,
        string? collateralMemo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (string.IsNullOrWhiteSpace(beneficiaryName))
            throw new ArgumentException("Beneficiary is required.", nameof(beneficiaryName));

        if (string.IsNullOrWhiteSpace(issuingBankName))
            throw new ArgumentException("Issuing bank is required.", nameof(issuingBankName));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var guarantee = new ObligationBankGuarantee(obligationId, createdBy)
        {
            LedgerId = ledgerId,
            Amount = amount,
            BeneficiaryName = beneficiaryName.Trim(),
            IssuingBankName = issuingBankName.Trim(),
            ExpiresOn = expiresOn,
            CollateralMemo = NormalizeOptional(collateralMemo),
            Status = BankGuaranteeStatus.Issued,
        };

        guarantee._domainEvents.Add(new ObligationBankGuaranteeCreatedEvent(ledgerId, obligationId, expiresOn, amount, at));
        return guarantee;
    }

    internal void TransitionTo(BankGuaranteeStatus target, DateOnly? closedOn = null, DateTimeOffset occurredAtUtc = default)
    {
        if (!BankGuaranteeStateMachine.CanTransition(Status, target))
            throw new InvalidOperationException($"Cannot transition bank guarantee from {Status} to {target}.");

        Status = target;
        if (closedOn is not null)
            ClosedOn = closedOn;

        RecordEdited(occurredAtUtc);
    }

    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new ObligationBankGuaranteeDeletedEvent(LedgerId, ObligationId, at));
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
        _domainEvents.Add(new ObligationBankGuaranteeEditedEvent(LedgerId, ObligationId, at));
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private ObligationBankGuarantee(Guid id, ulong? createdBy) : base(id, createdBy) { }
}