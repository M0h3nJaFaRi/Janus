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

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private Currency()
    {
        Name = null!;
    }

    private Currency(string id, ulong? createdBy) : base(id, createdBy)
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
        var currencyCode = CurrencyCode.Create(code);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var currency = new Currency(currencyCode.Value, createdBy)
            .SetName(name)
            .SetDecimalPlaces(decimalPlaces)
            .SetIsActive(isActive);

        currency.RaiseDomainEvent(new CurrencyCreatedEvent(currency.Id, at));
        return currency;
    }

    /// <summary>
    /// Applies editable metadata from <paramref name="input"/>.
    /// </summary>
    public void Update(Currency input, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (!HasChanges(input))
            return;

        SetName(input.Name);
        SetDecimalPlaces(input.DecimalPlaces);
        SetIsActive(input.IsActive);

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

    internal Currency SetName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name.Trim();
        return this;
    }

    internal Currency SetDecimalPlaces(byte decimalPlaces)
    {
        if (decimalPlaces > 8)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces), "Decimal places cannot exceed eight.");

        DecimalPlaces = decimalPlaces;
        return this;
    }

    internal Currency SetIsActive(bool isActive)
    {
        IsActive = isActive;
        return this;
    }

    internal bool HasChanges(Currency input) =>
        Name != input.Name
        || DecimalPlaces != input.DecimalPlaces
        || IsActive != input.IsActive;
}