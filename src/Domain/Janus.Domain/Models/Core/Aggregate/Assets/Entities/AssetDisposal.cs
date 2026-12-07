using Common.Domain.Collections;
using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>Partial or full disposal with FIFO lot allocations (AST-04).</summary>
public sealed class AssetDisposal : Entity<Guid>, ILedgerScoped
{
    private readonly DomainCollection<AssetDisposalLotAllocation> _allocations;
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private AssetDisposal()
    {
        _allocations = new DomainCollection<AssetDisposalLotAllocation>();
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent asset register row.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Civil disposal date.</summary>
    public DateOnly DisposedOn { get; private set; }

    /// <summary>Total quantity sold.</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Gross sale proceeds before disposal fees.</summary>
    public decimal GrossProceeds { get; private set; }

    /// <summary>Fees that reduce net proceeds (commission, tax withheld, etc.).</summary>
    public decimal DisposalFees { get; private set; }

    /// <summary>ISO currency for proceeds fields.</summary>
    public string CurrencyCode { get; private set; }

    /// <summary>Sum of slice realized gains and losses.</summary>
    public decimal TotalRealizedGainLoss { get; private set; }

    /// <summary>FIFO lot slices.</summary>
    public IReadOnlyList<AssetDisposalLotAllocation> Allocations => _allocations;

    /// <summary>Net proceeds allocated to slices.</summary>
    public decimal NetProceeds() => GrossProceeds - DisposalFees;

    internal static AssetDisposal Create(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        DateOnly disposedOn,
        decimal quantity,
        decimal grossProceeds,
        decimal disposalFees,
        string currencyCode,
        IReadOnlyList<FifoAllocationSlice> slices,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (disposalFees < 0m)
            throw new ArgumentOutOfRangeException(nameof(disposalFees));

        if (grossProceeds < 0m)
            throw new ArgumentOutOfRangeException(nameof(grossProceeds));

        if (disposalFees > grossProceeds)
            throw new InvalidOperationException("Disposal fees cannot exceed gross proceeds.");

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var disposal = new AssetDisposal(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetAssetId(assetId)
            .SetDisposedOn(disposedOn)
            .SetQuantity(quantity)
            .SetGrossProceeds(grossProceeds)
            .SetDisposalFees(disposalFees)
            .SetCurrencyCode(currencyCode);

        foreach (var slice in slices)
        {
            var row = AssetDisposalLotAllocation.Create(
                Guid.CreateVersion7(),
                ledgerId,
                disposal.Id,
                slice.Lot.Id,
                slice.Quantity,
                slice.AllocatedCostBasis,
                slice.AllocatedProceeds,
                slice.RealizedGainLoss,
                currencyCode,
                createdBy);
            disposal._allocations.Add(row);
        }

        disposal.TotalRealizedGainLoss = disposal._allocations.Sum(a => a.RealizedGainLoss);
        EntityDomainEventSupport.Raise(
            disposal._domainEvents,
            new AssetDisposedEvent(ledgerId, assetId, disposal.Id, quantity, disposal.TotalRealizedGainLoss, at));
        return disposal;
    }

    /// <summary>Soft-deletes the disposal and its lot allocations.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        foreach (var allocation in _allocations)
            allocation.Delete(deletedBy);

        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new AssetDisposalDeletedEvent(LedgerId, AssetId, Id, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    internal AssetDisposal SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal AssetDisposal SetAssetId(Guid assetId)
    {
        AssetId = assetId;
        return this;
    }

    internal AssetDisposal SetDisposedOn(DateOnly disposedOn)
    {
        DisposedOn = disposedOn;
        return this;
    }

    internal AssetDisposal SetQuantity(decimal quantity)
    {
        if (quantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(quantity));
        Quantity = quantity;
        return this;
    }

    internal AssetDisposal SetGrossProceeds(decimal grossProceeds)
    {
        if (grossProceeds < 0m)
            throw new ArgumentOutOfRangeException(nameof(grossProceeds));
        GrossProceeds = grossProceeds;
        return this;
    }

    internal AssetDisposal SetDisposalFees(decimal disposalFees)
    {
        if (disposalFees < 0m)
            throw new ArgumentOutOfRangeException(nameof(disposalFees));
        DisposalFees = disposalFees;
        return this;
    }

    internal AssetDisposal SetCurrencyCode(string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));
        CurrencyCode = code;
        return this;
    }

    private AssetDisposal(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _allocations = new DomainCollection<AssetDisposalLotAllocation>();
        CurrencyCode = null!;
    }
}