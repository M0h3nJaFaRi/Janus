using Common.Domain.Collections;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>Deterministic depreciation schedule for a capital asset (AST-05).</summary>
public sealed class AssetDepreciationSchedule : Entity<Guid>, ILedgerScoped
{
    private readonly DomainCollection<AssetDepreciationPeriod> _periods;

    private AssetDepreciationSchedule()
    {
        _periods = new DomainCollection<AssetDepreciationPeriod>();
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent asset identifier.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Calculation method.</summary>
    public DepreciationMethod Method { get; private set; }

    /// <summary>Depreciable amount at schedule start.</summary>
    public decimal DepreciableBasis { get; private set; }

    /// <summary>Residual value floor.</summary>
    public decimal SalvageValue { get; private set; }

    /// <summary>Total scheduled life in months.</summary>
    public int LifeMonths { get; private set; }

    /// <summary>Declining-balance multiplier (e.g. 2 for double-declining); unused for straight-line.</summary>
    public decimal DecliningBalanceMultiplier { get; private set; }

    /// <summary>Schedule anchor date (first period month).</summary>
    public DateOnly StartOn { get; private set; }

    /// <summary>Generated period rows ordered by index.</summary>
    public IReadOnlyList<AssetDepreciationPeriod> Periods => _periods;

    internal static AssetDepreciationSchedule Create(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        DepreciationMethod method,
        decimal depreciableBasis,
        decimal salvageValue,
        int lifeMonths,
        decimal decliningBalanceMultiplier,
        DateOnly startOn,
        IReadOnlyList<AssetDepreciationPeriod> periods,
        ulong? createdBy = null)
    {
        if (lifeMonths < 1)
            throw new ArgumentOutOfRangeException(nameof(lifeMonths));

        if (depreciableBasis < salvageValue)
            throw new ArgumentOutOfRangeException(nameof(depreciableBasis));

        if (salvageValue < 0m)
            throw new ArgumentOutOfRangeException(nameof(salvageValue));

        if (method == DepreciationMethod.DecliningBalance && decliningBalanceMultiplier <= 0m)
            throw new ArgumentOutOfRangeException(nameof(decliningBalanceMultiplier));

        var schedule = new AssetDepreciationSchedule(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetAssetId(assetId)
            .SetMethod(method)
            .SetDepreciableBasis(depreciableBasis)
            .SetSalvageValue(salvageValue)
            .SetLifeMonths(lifeMonths)
            .SetDecliningBalanceMultiplier(method == DepreciationMethod.DecliningBalance ? decliningBalanceMultiplier : 0m)
            .SetStartOn(startOn);

        foreach (var period in periods)
            schedule._periods.Add(period);

        return schedule;
    }

    /// <summary>Soft-deletes the schedule and period rows.</summary>
    internal void Delete(ulong? deletedBy = null)
    {
        foreach (var period in _periods)
            period.Delete(deletedBy);

        MarkAsRemoved(deletedBy);
    }

    internal AssetDepreciationSchedule SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal AssetDepreciationSchedule SetAssetId(Guid assetId)
    {
        AssetId = assetId;
        return this;
    }

    internal AssetDepreciationSchedule SetMethod(DepreciationMethod method)
    {
        Method = method;
        return this;
    }

    internal AssetDepreciationSchedule SetDepreciableBasis(decimal depreciableBasis)
    {
        if (depreciableBasis < 0m)
            throw new ArgumentOutOfRangeException(nameof(depreciableBasis));
        DepreciableBasis = depreciableBasis;
        return this;
    }

    internal AssetDepreciationSchedule SetSalvageValue(decimal salvageValue)
    {
        if (salvageValue < 0m)
            throw new ArgumentOutOfRangeException(nameof(salvageValue));
        SalvageValue = salvageValue;
        return this;
    }

    internal AssetDepreciationSchedule SetLifeMonths(int lifeMonths)
    {
        if (lifeMonths < 1)
            throw new ArgumentOutOfRangeException(nameof(lifeMonths));
        LifeMonths = lifeMonths;
        return this;
    }

    internal AssetDepreciationSchedule SetDecliningBalanceMultiplier(decimal decliningBalanceMultiplier)
    {
        DecliningBalanceMultiplier = decliningBalanceMultiplier;
        return this;
    }

    internal AssetDepreciationSchedule SetStartOn(DateOnly startOn)
    {
        StartOn = startOn;
        return this;
    }

    private AssetDepreciationSchedule(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _periods = new DomainCollection<AssetDepreciationPeriod>();
    }
}