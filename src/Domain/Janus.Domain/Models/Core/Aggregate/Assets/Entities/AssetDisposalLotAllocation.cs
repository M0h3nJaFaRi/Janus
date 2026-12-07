using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>FIFO link between a disposal and a consumed lot slice.</summary>
public sealed class AssetDisposalLotAllocation : Entity<Guid>, ILedgerScoped
{
    private AssetDisposalLotAllocation()
    {
        CurrencyCode = null!;
    }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent disposal.</summary>
    public Guid DisposalId { get; private set; }

    /// <summary>Consumed acquisition lot.</summary>
    public Guid LotId { get; private set; }

    /// <summary>Quantity taken from the lot.</summary>
    public decimal Quantity { get; private set; }

    /// <summary>Cost basis for the slice (unit cost + fee pro-rata).</summary>
    public decimal AllocatedCostBasis { get; private set; }

    /// <summary>Proceeds attributed to the slice.</summary>
    public decimal AllocatedProceeds { get; private set; }

    /// <summary>Realized gain or loss for the slice.</summary>
    public decimal RealizedGainLoss { get; private set; }

    /// <summary>Currency for monetary fields.</summary>
    public string CurrencyCode { get; private set; }

    internal static AssetDisposalLotAllocation Create(
        Guid id,
        Guid ledgerId,
        Guid disposalId,
        Guid lotId,
        decimal quantity,
        decimal allocatedCostBasis,
        decimal allocatedProceeds,
        decimal realizedGainLoss,
        string currencyCode,
        ulong? createdBy = null)
    {
        if (quantity <= 0m)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        return new AssetDisposalLotAllocation(id, createdBy)
        {
            LedgerId = ledgerId,
            DisposalId = disposalId,
            LotId = lotId,
            Quantity = quantity,
            AllocatedCostBasis = allocatedCostBasis,
            AllocatedProceeds = allocatedProceeds,
            RealizedGainLoss = realizedGainLoss,
            CurrencyCode = code,
        };
    }

    /// <summary>Soft-deletes the allocation slice.</summary>
    internal void Delete(ulong? deletedBy = null) => MarkAsRemoved(deletedBy);

    private AssetDisposalLotAllocation(Guid id, ulong? createdBy) : base(id, createdBy) { }
}