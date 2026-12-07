using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>One idempotent deposit interest accrual period (AST-06).</summary>
public sealed class AssetDepositInterestAccrual : AggregateRoot<Guid>, ILedgerScoped
{
    private AssetDepositInterestAccrual()
    {
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Deposit asset receiving interest.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Inclusive period start.</summary>
    public DateOnly PeriodStartOn { get; private set; }

    /// <summary>Inclusive period end (accrual date).</summary>
    public DateOnly PeriodEndOn { get; private set; }

    /// <summary>Principal used for the accrual.</summary>
    public decimal PrincipalBasis { get; private set; }

    /// <summary>Accrued interest amount.</summary>
    public decimal InterestAmount { get; private set; }

    /// <summary>Accrual currency.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Posting status.</summary>
    public AssetDepositInterestAccrualStatus Status { get; private set; }

    /// <summary>Ledger transaction facade after posting.</summary>
    public Guid? LedgerTransactionId { get; private set; }

    /// <summary>Creates a pending accrual row.</summary>
    public static AssetDepositInterestAccrual CreatePending(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        DateOnly periodStartOn,
        DateOnly periodEndOn,
        decimal principalBasis,
        decimal interestAmount,
        string currencyCode,
        ulong? createdBy = null)
    {
        if (periodEndOn < periodStartOn)
            throw new ArgumentException("Period end must be on or after start.");

        var row = new AssetDepositInterestAccrual(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetAssetId(assetId)
            .SetPeriodStartOn(periodStartOn)
            .SetPeriodEndOn(periodEndOn)
            .SetPrincipalBasis(principalBasis)
            .SetInterestAmount(interestAmount)
            .SetCurrencyCode(currencyCode)
            .SetStatus(AssetDepositInterestAccrualStatus.Pending);

        return row;
    }

    /// <summary>Marks the accrual posted.</summary>
    public void MarkPosted(Guid ledgerTransactionId, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == AssetDepositInterestAccrualStatus.Posted
            && LedgerTransactionId == ledgerTransactionId)
            return;

        if (Status == AssetDepositInterestAccrualStatus.Skipped)
            throw new InvalidOperationException("Cannot post a skipped accrual.");

        SetStatus(AssetDepositInterestAccrualStatus.Posted);
        SetLedgerTransactionId(ledgerTransactionId);
        Touch(modifiedBy);
        _ = DomainEventTiming.Resolve(occurredAtUtc);
    }

    /// <summary>Soft-deletes the accrual row.</summary>
    public void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    internal AssetDepositInterestAccrual SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal AssetDepositInterestAccrual SetAssetId(Guid assetId)
    {
        AssetId = assetId;
        return this;
    }

    internal AssetDepositInterestAccrual SetPeriodStartOn(DateOnly periodStartOn)
    {
        PeriodStartOn = periodStartOn;
        return this;
    }

    internal AssetDepositInterestAccrual SetPeriodEndOn(DateOnly periodEndOn)
    {
        if (periodEndOn < PeriodStartOn && PeriodStartOn != default)
            throw new ArgumentException("Period end must be on or after start.");
        PeriodEndOn = periodEndOn;
        return this;
    }

    internal AssetDepositInterestAccrual SetPrincipalBasis(decimal principalBasis)
    {
        if (principalBasis < 0m)
            throw new ArgumentOutOfRangeException(nameof(principalBasis));
        PrincipalBasis = principalBasis;
        return this;
    }

    internal AssetDepositInterestAccrual SetInterestAmount(decimal interestAmount)
    {
        if (interestAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(interestAmount));
        InterestAmount = interestAmount;
        return this;
    }

    internal AssetDepositInterestAccrual SetCurrencyCode(string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));
        CurrencyCode = code;
        return this;
    }

    internal AssetDepositInterestAccrual SetStatus(AssetDepositInterestAccrualStatus status)
    {
        Status = status;
        return this;
    }

    internal AssetDepositInterestAccrual SetLedgerTransactionId(Guid? ledgerTransactionId)
    {
        LedgerTransactionId = ledgerTransactionId;
        return this;
    }

    private AssetDepositInterestAccrual(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        CurrencyCode = null!;
    }
}