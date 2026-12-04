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
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>User-visible label.</summary>
    public string Name { get; private set; } = null!;

    /// <summary>Optional notes.</summary>
    public string? Memo { get; private set; }

    /// <summary>Asset classification.</summary>
    public AssetKind Kind { get; private set; }

    /// <summary>Chart asset account linked to this register row.</summary>
    public ulong AssetAccountId { get; private set; }

    /// <summary>Default ISO currency for lots and valuations.</summary>
    public string CurrencyCode { get; private set; } = null!;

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
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var asset = new Asset(id, createdBy)
        {
            LedgerId = ledgerId,
            Name = name.Trim(),
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
            Kind = kind,
            AssetAccountId = assetAccountId,
            CurrencyCode = code,
        };

        var lot = AssetLot.Create(
            Guid.CreateVersion7(),
            ledgerId,
            asset.Id,
            1,
            quantity,
            unitCost,
            acquisitionFees,
            code,
            acquiredOn,
            createdBy,
            at);

        asset._lots.Add(lot);
        foreach (var ev in lot.CollectAndClearDomainEvents())
            asset.RaiseDomainEvent(ev);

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

    /// <summary>Updates display metadata.</summary>
    public void Update(string name, string? memo, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        Name = name.Trim();
        Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim();
        Touch(modifiedBy);

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetEditedEvent(LedgerId, Id, at));
    }

    /// <summary>Soft-deletes the asset register row.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        RaiseDomainEvent(new AssetDeletedEvent(LedgerId, Id, at));
    }

    private Asset(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _lots = new DomainCollection<AssetLot>();
        _valuations = new DomainCollection<AssetValuation>();
        _disposals = new DomainCollection<AssetDisposal>();
    }
}