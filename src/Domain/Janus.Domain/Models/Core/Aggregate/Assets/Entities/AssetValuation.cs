using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Assets.Entities;

/// <summary>Append-only market-value observation.</summary>
public sealed class AssetValuation : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private AssetValuation() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent asset identifier.</summary>
    public Guid AssetId { get; private set; }

    /// <summary>Civil date from which the value applies (inclusive).</summary>
    public DateOnly EffectiveOn { get; private set; }

    /// <summary>Total market value in valuation currency.</summary>
    public decimal MarketValue { get; private set; }

    /// <summary>ISO 4217 currency for market value.</summary>
    public string CurrencyCode { get; private set; } = null!;

    /// <summary>Valuation origin.</summary>
    public AssetValuationSource Source { get; private set; }

    /// <summary>Optional user notes.</summary>
    public string? Memo { get; private set; }

    /// <summary>Records a manual valuation row.</summary>
    public static AssetValuation RecordManual(
        Guid id,
        Guid ledgerId,
        Guid assetId,
        DateOnly effectiveOn,
        decimal marketValue,
        string currencyCode,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (marketValue < 0m)
            throw new ArgumentOutOfRangeException(nameof(marketValue));

        var code = currencyCode.Trim().ToUpperInvariant();
        if (code.Length != 3)
            throw new ArgumentException("Currency code must be ISO 4217.", nameof(currencyCode));

        var at = DomainEventTiming.Resolve(occurredAtUtc);
        var row = new AssetValuation(id, createdBy)
        {
            LedgerId = ledgerId,
            AssetId = assetId,
            EffectiveOn = effectiveOn,
            MarketValue = marketValue,
            CurrencyCode = code,
            Source = AssetValuationSource.Manual,
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
        };

        row._domainEvents.Add(new AssetValuationRecordedEvent(ledgerId, assetId, id, effectiveOn, marketValue, at));
        return row;
    }

    /// <summary>Soft-deletes the valuation row.</summary>
    internal void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(_domainEvents, new AssetValuationDeletedEvent(LedgerId, AssetId, Id, at));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private AssetValuation(Guid id, ulong? createdBy) : base(id, createdBy) { }
}