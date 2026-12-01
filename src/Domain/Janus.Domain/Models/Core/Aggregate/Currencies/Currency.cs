using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Aggregate.Currencies.Events;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.Currencies;

/// <summary>
/// Platform ISO currency definition (LED-07). Not ledger-scoped.
/// </summary>
public sealed class Currency : AggregateRoot<string>
{
    /// <summary>
    /// Display name (e.g. Iranian Rial).
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Minor units used when rounding at posting boundaries (ADR 0001).
    /// </summary>
    public byte DecimalPlaces { get; private set; }

    /// <summary>
    /// When false, the code cannot be selected for new accounts.
    /// </summary>
    public bool IsActive { get; private set; }

    private Currency()
    {
        Name = null!;
    }

    /// <summary>
    /// Creates a platform currency; <see cref="AggregateRoot{TId}.Id"/> is the ISO code.
    /// </summary>
    public static Currency Create(
        string code,
        string name,
        byte decimalPlaces,
        bool isActive = true,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (decimalPlaces > 8)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces), "Decimal places cannot exceed eight.");

        var currencyCode = CurrencyCode.Create(code);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var currency = new Currency(currencyCode.Value, createdBy)
        {
            Name = name.Trim(),
            DecimalPlaces = decimalPlaces,
            IsActive = isActive,
        };

        currency.RaiseDomainEvent(new CurrencyCreatedEvent(currency.Id, at));
        return currency;
    }

    /// <summary>
    /// Updates display metadata and activation flag.
    /// </summary>
    public void UpdateMetadata(
        string name,
        byte decimalPlaces,
        bool isActive,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (decimalPlaces > 8)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces), "Decimal places cannot exceed eight.");

        Name = name.Trim();
        DecimalPlaces = decimalPlaces;
        IsActive = isActive;
        Touch(modifiedBy);
        RaiseDomainEvent(new CurrencyEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the currency definition.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new CurrencyDeletedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    private Currency(string id, ulong? createdBy) : base(id, createdBy)
    {
        Name = null!;
    }
}