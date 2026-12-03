using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerLiabilityProfiles;

/// <summary>
/// LED-12 settings for a credit/BNPL liability account within a ledger.
/// </summary>
public sealed class LedgerLiabilityProfile : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerLiabilityProfile() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Linked liability chart-of-accounts node.</summary>
    public ulong AccountId { get; private set; }

    /// <summary>Credit card vs BNPL semantics.</summary>
    public LiabilityAccountKind Kind { get; private set; }

    /// <summary>Optional envelope that receives automatic payment-reserve increases on purchase.</summary>
    public Guid? PaymentReserveEnvelopeId { get; private set; }

    /// <summary>Optional category used for fees and interest splits.</summary>
    public Guid? FeesInterestCategoryId { get; private set; }

    /// <summary>
    /// Creates a liability profile for an existing liability account.
    /// </summary>
    public static LedgerLiabilityProfile Create(
        Guid id,
        Guid ledgerId,
        ulong accountId,
        LiabilityAccountKind kind,
        Guid? paymentReserveEnvelopeId = null,
        Guid? feesInterestCategoryId = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var profile = new LedgerLiabilityProfile(id, createdBy)
        {
            LedgerId = ledgerId,
            AccountId = accountId,
            Kind = kind,
            PaymentReserveEnvelopeId = paymentReserveEnvelopeId,
            FeesInterestCategoryId = feesInterestCategoryId,
        };

        profile.RaiseDomainEvent(new LedgerLiabilityProfileCreatedEvent(ledgerId, profile.Id, at));
        return profile;
    }

    /// <summary>Updates reserve envelope and fee category links.</summary>
    public void Update(
        Guid? paymentReserveEnvelopeId,
        Guid? feesInterestCategoryId,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        PaymentReserveEnvelopeId = paymentReserveEnvelopeId;
        FeesInterestCategoryId = feesInterestCategoryId;
        Touch(modifiedBy);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new LedgerLiabilityProfileEditedEvent(LedgerId, Id, at));
    }

    private LedgerLiabilityProfile(Guid id, ulong? createdBy) : base(id, createdBy) { }
}