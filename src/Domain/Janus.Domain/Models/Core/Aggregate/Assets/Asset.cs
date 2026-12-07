using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Assets;

/// <summary>Ledger-scoped capital asset or investment register row (AST-01).</summary>
public sealed class Asset : AggregateRoot<Guid>, ILedgerScoped
{
    private readonly DomainCollection<AssetLot> _lots;
    private readonly DomainCollection<AssetValuation> _valuations;
    private readonly DomainCollection<AssetDisposal> _disposals;
    private AssetDepreciationSchedule? _depreciationSchedule;
    private AssetDepositInterestPlan? _depositInterestPlan;
    private AssetPreciousMetalProfile? _preciousMetalProfile;

    private Asset()
    {
        _lots = new DomainCollection<AssetLot>();
        _valuations = new DomainCollection<AssetValuation>();
        _disposals = new DomainCollection<AssetDisposal>();
        Name = null!;
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-visible label.</summary>
    public string Name { get; private set; }

    /// <summary>Optional notes.</summary>
    public string? Memo { get; private set; }

    /// <summary>Asset classification.</summary>
    public AssetKind Kind { get; private set; }

    /// <summary>Chart asset account linked to this register row.</summary>
    public ulong AssetAccountId { get; private set; }

    /// <summary>Default ISO currency for lots and valuations.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Acquisition lots ordered by sequence.</summary>
    public IReadOnlyList<AssetLot> Lots => _lots;

    /// <summary>Append-only valuation history.</summary>
    public IReadOnlyList<AssetValuation> Valuations => _valuations;

    /// <summary>FIFO disposals in recorded order.</summary>
    public IReadOnlyList<AssetDisposal> Disposals => _disposals;

    /// <summary>Configured depreciation schedule when present (AST-05).</summary>
    public AssetDepreciationSchedule? DepreciationSchedule => _depreciationSchedule;

    /// <summary>Deposit interest automation settings when present (AST-06).</summary>
    public AssetDepositInterestPlan? DepositInterestPlan => _depositInterestPlan;

    /// <summary>Gold/coin weight, purity, ojrat, and tax when present (AST-09).</summary>
    public AssetPreciousMetalProfile? PreciousMetalProfile => _preciousMetalProfile;

    /// <summary>Creates an asset with an initial purchase lot.</summary>
    public static Asset CreateWithInitialLot(
        Guid id,
        Guid ledgerId,
        string name,
        AssetKind kind,
        ulong assetAccountId,
        string currencyCode,
        decimal quantity,
        decimal unitCost,
        decimal acquisitionFees,
        DateOnly acquiredOn,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var asset = new Asset(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetMemo(memo)
            .SetKind(kind)
            .SetAssetAccountId(assetAccountId)
            .SetCurrencyCode(currencyCode);

        var lot = AssetLot.Create(
            Guid.CreateVersion7(),
            ledgerId,
            asset.Id,
            1,
            quantity,
            unitCost,
            acquisitionFees,
            currencyCode,
            acquiredOn,
            createdBy,
            at);

        asset._lots.Add(lot);
        foreach (var ev in lot.CollectAndClearDomainEvents())
            asset.RaiseDomainEvent(ev);

        asset.RaiseDomainEvent(new AssetCreatedEvent(ledgerId, asset.Id, kind, at));
        return asset;
    }

    /// <summary>Factory for <see cref="Update"/> input (raises a created event on the throwaway instance).</summary>
    public static Asset Create(
        Guid id,
        Guid ledgerId,
        string name,
        AssetKind kind,
        ulong assetAccountId,
        string currencyCode,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var asset = new Asset(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetName(name)
            .SetMemo(memo)
            .SetKind(kind)
            .SetAssetAccountId(assetAccountId)
            .SetCurrencyCode(currencyCode);

        asset.RaiseDomainEvent(new AssetCreatedEvent(ledgerId, asset.Id, kind, at));
        return asset;
    }

    /// <summary>Whether <see cref="AssetKind"/> requires a precious-metal profile.</summary>
    public static bool RequiresPreciousMetalProfile(AssetKind kind) =>
        kind is AssetKind.Gold or AssetKind.Coin;

    /// <summary>Adds another acquisition lot in the asset currency.</summary>
    public AssetLot AddLot(
        decimal quantity,
        decimal unitCost,
        decimal acquisitionFees,
        DateOnly acquiredOn,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var sequence = _lots.Count + 1;
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var lot = AssetLot.Create(
            Guid.CreateVersion7(),
            LedgerId,
            Id,
            sequence,
            quantity,
            unitCost,
            acquisitionFees,
            CurrencyCode,
            acquiredOn,
            createdBy,
            at);

        _lots.Add(lot);
        foreach (var ev in lot.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);

        Touch(createdBy);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return lot;
    }

    /// <summary>Appends a manual valuation (AST-02).</summary>
    public AssetValuation RecordManualValuation(
        DateOnly effectiveOn,
        decimal marketValue,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = AssetValuation.RecordManual(
            Guid.CreateVersion7(),
            LedgerId,
            Id,
            effectiveOn,
            marketValue,
            CurrencyCode,
            memo,
            createdBy,
            at);

        _valuations.Add(row);
        foreach (var ev in row.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);

        Touch(createdBy);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return row;
    }

    /// <summary>Records a FIFO disposal and reduces open lot quantities (AST-04).</summary>
    public AssetDisposal RecordDisposal(
        DateOnly disposedOn,
        decimal quantity,
        decimal grossProceeds,
        decimal disposalFees,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var netProceeds = grossProceeds - disposalFees;
        var slices = FifoLotAllocator.Allocate(_lots, quantity, netProceeds);

        foreach (var slice in slices)
            slice.Lot.ConsumeQuantity(slice.Quantity);

        var disposal = AssetDisposal.Create(
            Guid.CreateVersion7(),
            LedgerId,
            Id,
            disposedOn,
            quantity,
            grossProceeds,
            disposalFees,
            CurrencyCode,
            slices,
            createdBy,
            occurredAtUtc);

        _disposals.Add(disposal);
        foreach (var ev in disposal.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);

        Touch(createdBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return disposal;
    }

    /// <summary>Cumulative realized P&amp;L from all disposals.</summary>
    public decimal TotalRealizedGainLoss() => _disposals.Sum(d => d.TotalRealizedGainLoss);

    /// <summary>Replaces the depreciation schedule with a newly generated row set (AST-05).</summary>
    public AssetDepreciationSchedule ConfigureDepreciationSchedule(
        DepreciationMethod method,
        decimal depreciableBasis,
        decimal salvageValue,
        int lifeMonths,
        decimal decliningBalanceMultiplier,
        DateOnly startOn,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Kind == AssetKind.Deposit)
            throw new InvalidOperationException("Deposit assets are not depreciated.");

        var rows = DepreciationScheduleGenerator.Generate(
            method, depreciableBasis, salvageValue, lifeMonths, decliningBalanceMultiplier, startOn);

        var scheduleId = Guid.CreateVersion7();
        var periods = DepreciationScheduleGenerator.ToEntities(LedgerId, scheduleId, rows, createdBy);

        _depreciationSchedule = AssetDepreciationSchedule.Create(
            scheduleId,
            LedgerId,
            Id,
            method,
            depreciableBasis,
            salvageValue,
            lifeMonths,
            decliningBalanceMultiplier,
            startOn,
            periods,
            createdBy);

        Touch(createdBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return _depreciationSchedule;
    }

    /// <summary>Creates or updates automatic deposit interest settings (AST-06).</summary>
    public AssetDepositInterestPlan ConfigureDepositInterestPlan(
        decimal annualNominalRate,
        byte accrualDayOfMonth,
        ulong incomeAccountId,
        DateOnly accruesFrom,
        bool isActive,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (Kind != AssetKind.Deposit)
            throw new InvalidOperationException("Deposit interest applies only to deposit assets.");

        if (_depositInterestPlan is null)
        {
            _depositInterestPlan = AssetDepositInterestPlan.Create(
                Guid.CreateVersion7(),
                LedgerId,
                Id,
                annualNominalRate,
                accrualDayOfMonth,
                incomeAccountId,
                accruesFrom,
                isActive,
                createdBy);
        }
        else
        {
            _depositInterestPlan.Replace(
                annualNominalRate,
                accrualDayOfMonth,
                incomeAccountId,
                accruesFrom,
                isActive,
                createdBy);
        }

        Touch(createdBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return _depositInterestPlan;
    }

    /// <summary>Creates or replaces gold/coin physical attributes (AST-09).</summary>
    public AssetPreciousMetalProfile ConfigurePreciousMetalProfile(
        decimal weightGrams,
        decimal purityKarat,
        decimal makingChargeAmount,
        decimal taxAmount,
        string? coinDenomination,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (!RequiresPreciousMetalProfile(Kind))
            throw new InvalidOperationException("Precious metal profile applies only to gold or coin assets.");

        if (Kind == AssetKind.Coin && string.IsNullOrWhiteSpace(coinDenomination))
            throw new ArgumentException("Coin denomination is required for coin assets.", nameof(coinDenomination));

        if (_preciousMetalProfile is null)
        {
            _preciousMetalProfile = AssetPreciousMetalProfile.Create(
                Guid.CreateVersion7(),
                LedgerId,
                Id,
                weightGrams,
                purityKarat,
                makingChargeAmount,
                taxAmount,
                coinDenomination,
                createdBy);
        }
        else
        {
            _preciousMetalProfile.Replace(
                weightGrams,
                purityKarat,
                makingChargeAmount,
                taxAmount,
                coinDenomination,
                createdBy);
        }

        Touch(createdBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
        return _preciousMetalProfile;
    }

    /// <summary>Applies editable fields from <paramref name="input"/>.</summary>
    public void Update(Asset input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetMemo(input.Memo);

        Touch(modifiedBy);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the asset register row and owned child rows.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var lot in _lots)
        {
            lot.Delete(deletedBy, at);
            foreach (var ev in lot.CollectAndClearDomainEvents())
                RaiseDomainEvent(ev);
        }

        foreach (var valuation in _valuations)
        {
            valuation.Delete(deletedBy, at);
            foreach (var ev in valuation.CollectAndClearDomainEvents())
                RaiseDomainEvent(ev);
        }

        foreach (var disposal in _disposals)
        {
            disposal.Delete(deletedBy, at);
            foreach (var ev in disposal.CollectAndClearDomainEvents())
                RaiseDomainEvent(ev);
        }

        _depreciationSchedule?.Delete(deletedBy);
        _depositInterestPlan?.Delete(deletedBy);
        _preciousMetalProfile?.Delete(deletedBy);

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new AssetDeletedEvent(LedgerId, Id, at));
    }

    internal Asset SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal Asset SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));
        Name = name.Trim();
        return this;
    }

    internal Asset SetMemo(string? memo)
    {
        Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim();
        return this;
    }

    internal Asset SetKind(AssetKind kind)
    {
        Kind = kind;
        return this;
    }

    internal Asset SetAssetAccountId(ulong assetAccountId)
    {
        AssetAccountId = assetAccountId;
        return this;
    }

    internal Asset SetCurrencyCode(string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));
        CurrencyCode = code;
        return this;
    }

    internal bool HasChanges(Asset input) =>
        Name != input.Name
        || Memo != input.Memo;

    private Asset(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _lots = new DomainCollection<AssetLot>();
        _valuations = new DomainCollection<AssetValuation>();
        _disposals = new DomainCollection<AssetDisposal>();
        Name = null!;
        CurrencyCode = null!;
    }
}