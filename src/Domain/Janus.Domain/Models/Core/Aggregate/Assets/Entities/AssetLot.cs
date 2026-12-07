using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>One acquisition lot with FIFO remaining quantity.</summary>
public sealed class AssetLot : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private AssetLot() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent asset identifier.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>1-based sequence within the asset.</summary>
    public int SequenceNumber { get; private set; }

    /// <summary>Original acquired quantity.</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Open quantity for FIFO (decreases on disposal).</summary>
    public decimal RemainingQuantity { get; private set; }

    /// <summary>Per-unit acquisition price excluding fees.</summary>
    public decimal UnitCost { get; private set; }

    /// <summary>Total fees capitalized into this lot.</summary>
    public decimal AcquisitionFees { get; private set; }

    /// <summary>ISO 4217 currency for cost fields.</summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>Civil acquisition date.</summary>
    public DateOnly AcquiredOn { get; private set; }

    /// <summary>Creates a new acquisition lot.</summary>
    public static AssetLot Create(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        int sequenceNumber,
        decimal quantity,
        decimal unitCost,
        decimal acquisitionFees,
        string currencyCode,
        DateOnly acquiredOn,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (sequenceNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber));

        if (quantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (unitCost < 0m)
            throw new ArgumentOutOfRangeException(nameof(unitCost));

        if (acquisitionFees < 0m)
            throw new ArgumentOutOfRangeException(nameof(acquisitionFees));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var lot = new AssetLot(id, createdBy)
        {
            LedgerId = ledgerId,
            AssetId = assetId,
            SequenceNumber = sequenceNumber,
            Quantity = quantity,
            RemainingQuantity = quantity,
            UnitCost = unitCost,
            AcquisitionFees = acquisitionFees,
            CurrencyCode = code,
            AcquiredOn = acquiredOn,
        };

        lot._domainEvents.Add(new AssetLotCreatedEvent(ledgerId, assetId, id, sequenceNumber, quantity, acquiredOn, at));
        return lot;
    }

    /// <summary>Total capitalized cost for the original lot quantity.</summary>
    public decimal TotalAcquisitionCost() => Quantity * UnitCost + AcquisitionFees;

    /// <summary>Allocated cost for the remaining open quantity.</summary>
    public decimal RemainingCostBasis()
    {
        if (RemainingQuantity <= 0m)
            return 0m;

        if (RemainingQuantity >= Quantity)
            return TotalAcquisitionCost();

        var ratio = RemainingQuantity / Quantity;
        return TotalAcquisitionCost() * ratio;
    }

    /// <summary>Reduces open quantity after a FIFO allocation.</summary>
    internal void ConsumeQuantity(decimal quantity)
    {
        if (quantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (quantity > RemainingQuantity)
            throw new InvalidOperationException("Cannot consume more than the lot remaining quantity.");

        RemainingQuantity -= quantity;
    }

    /// <summary>Soft-deletes the lot.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new AssetLotDeletedEvent(LedgerId, AssetId, Id, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private AssetLot(Guid id, ulong? createdBy) : base(id, createdBy) { }
}