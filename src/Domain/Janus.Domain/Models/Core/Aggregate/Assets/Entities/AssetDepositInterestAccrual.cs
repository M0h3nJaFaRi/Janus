using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>One idempotent deposit interest accrual period (AST-06).</summary>
public sealed class AssetDepositInterestAccrual : AggregateRoot<Guid>, ILedgerScoped
{
    private AssetDepositInterestAccrual() { }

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
    public string CurrencyCode { get; private set; } = null!;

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

        if (principalBasis < 0m)
            throw new ArgumentOutOfRangeException(nameof(principalBasis));

        if (interestAmount < 0m)
            throw new ArgumentOutOfRangeException(nameof(interestAmount));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        return new AssetDepositInterestAccrual(id, createdBy)
        {
            LedgerId = ledgerId,
            AssetId = assetId,
            PeriodStartOn = periodStartOn,
            PeriodEndOn = periodEndOn,
            PrincipalBasis = principalBasis,
            InterestAmount = interestAmount,
            CurrencyCode = code,
            Status = AssetDepositInterestAccrualStatus.Pending,
        };
    }

    private AssetDepositInterestAccrual(Guid id, ulong? createdBy) : base(id, createdBy) { }

    /// <summary>Marks the accrual posted.</summary>
    public void MarkPosted(Guid ledgerTransactionId, DateTimeOffset occurredAtUtc = default)
    {
        if (Status == AssetDepositInterestAccrualStatus.Posted)
            return;

        if (Status == AssetDepositInterestAccrualStatus.Skipped)
            throw new InvalidOperationException("Cannot post a skipped accrual.");

        Status = AssetDepositInterestAccrualStatus.Posted;
        LedgerTransactionId = ledgerTransactionId;
        Touch();
    }
}