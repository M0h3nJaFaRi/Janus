using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>Automatic deposit interest settings for a deposit asset (AST-06).</summary>
public sealed class AssetDepositInterestPlan : Entity<Guid>, ILedgerScoped
{
    private AssetDepositInterestPlan() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent deposit asset.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Nominal annual rate as a fraction (0.18 = 18%).</summary>
    public decimal AnnualNominalRate { get; private set; }

    /// <summary>Day of month (1–28) when each accrual period ends.</summary>
    public byte AccrualDayOfMonth { get; private set; }

    /// <summary>Interest income chart account.</summary>
    public ulong IncomeAccountId { get; private set; }

    /// <summary>First date interest may accrue.</summary>
    public DateOnly AccruesFrom { get; private set; }

    /// <summary>Whether the scheduler should accrue interest.</summary>
    public bool IsActive { get; private set; }

    internal static AssetDepositInterestPlan Create(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        decimal annualNominalRate,
        byte accrualDayOfMonth,
        ulong incomeAccountId,
        DateOnly accruesFrom,
        bool isActive = true,
        ulong? createdBy = null) =>
        new AssetDepositInterestPlan(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetAssetId(assetId)
            .SetAnnualNominalRate(annualNominalRate)
            .SetAccrualDayOfMonth(accrualDayOfMonth)
            .SetIncomeAccountId(incomeAccountId)
            .SetAccruesFrom(accruesFrom)
            .SetIsActive(isActive);

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    internal void Update(AssetDepositInterestPlan input, ulong? modifiedBy = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetAnnualNominalRate(input.AnnualNominalRate);
        SetAccrualDayOfMonth(input.AccrualDayOfMonth);
        SetIncomeAccountId(input.IncomeAccountId);
        SetAccruesFrom(input.AccruesFrom);
        SetIsActive(input.IsActive);
        Touch(modifiedBy);
    }

    internal void Replace(
        decimal annualNominalRate,
        byte accrualDayOfMonth,
        ulong incomeAccountId,
        DateOnly accruesFrom,
        bool isActive,
        ulong? modifiedBy = null)
    {
        var incoming = Create(
            Id,
            LedgerId,
            AssetId,
            annualNominalRate,
            accrualDayOfMonth,
            incomeAccountId,
            accruesFrom,
            isActive,
            modifiedBy);
        Update(incoming, modifiedBy);
    }

    /// <summary>Soft-deletes the plan row.</summary>
    internal void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    internal AssetDepositInterestPlan SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal AssetDepositInterestPlan SetAssetId(Guid assetId)
    {
        AssetId = assetId;
        return this;
    }

    internal AssetDepositInterestPlan SetAnnualNominalRate(decimal annualNominalRate)
    {
        if (annualNominalRate < 0m)
            throw new ArgumentOutOfRangeException(nameof(annualNominalRate));
        AnnualNominalRate = annualNominalRate;
        return this;
    }

    internal AssetDepositInterestPlan SetAccrualDayOfMonth(byte accrualDayOfMonth)
    {
        if (accrualDayOfMonth is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(accrualDayOfMonth));
        AccrualDayOfMonth = accrualDayOfMonth;
        return this;
    }

    internal AssetDepositInterestPlan SetIncomeAccountId(ulong incomeAccountId)
    {
        IncomeAccountId = incomeAccountId;
        return this;
    }

    internal AssetDepositInterestPlan SetAccruesFrom(DateOnly accruesFrom)
    {
        AccruesFrom = accruesFrom;
        return this;
    }

    internal AssetDepositInterestPlan SetIsActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }

    internal bool HasChanges(AssetDepositInterestPlan input) =>
        AnnualNominalRate != input.AnnualNominalRate
        || AccrualDayOfMonth != input.AccrualDayOfMonth
        || IncomeAccountId != input.IncomeAccountId
        || AccruesFrom != input.AccruesFrom
        || IsActive != input.IsActive;

    private AssetDepositInterestPlan(Guid id, ulong? createdBy) : base(id, createdBy) { }
}