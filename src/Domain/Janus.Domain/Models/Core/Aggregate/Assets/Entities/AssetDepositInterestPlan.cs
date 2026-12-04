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
        ulong? createdBy = null)
    {
        if (annualNominalRate < 0m)
            throw new ArgumentOutOfRangeException(nameof(annualNominalRate));

        if (accrualDayOfMonth is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(accrualDayOfMonth));

        return new AssetDepositInterestPlan(id, createdBy)
        {
            LedgerId = ledgerId,
            AssetId = assetId,
            AnnualNominalRate = annualNominalRate,
            AccrualDayOfMonth = accrualDayOfMonth,
            IncomeAccountId = incomeAccountId,
            AccruesFrom = accruesFrom,
            IsActive = isActive,
        };
    }

    internal void Replace(
        decimal annualNominalRate,
        byte accrualDayOfMonth,
        ulong incomeAccountId,
        DateOnly accruesFrom,
        bool isActive,
        ulong? modifiedBy = null)
    {
        if (annualNominalRate < 0m)
            throw new ArgumentOutOfRangeException(nameof(annualNominalRate));

        if (accrualDayOfMonth is < 1 or > 28)
            throw new ArgumentOutOfRangeException(nameof(accrualDayOfMonth));

        AnnualNominalRate = annualNominalRate;
        AccrualDayOfMonth = accrualDayOfMonth;
        IncomeAccountId = incomeAccountId;
        AccruesFrom = accruesFrom;
        IsActive = isActive;
        Touch(modifiedBy);
    }

    private AssetDepositInterestPlan(Guid id, ulong? createdBy) : base(id, createdBy) { }
}