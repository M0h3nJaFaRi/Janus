using Common.Domain.Core;

namespace Janus.Domain.Models.Core.ValueObjects;

/// <summary>
/// Monetary amount paired with currency (ADR 0001). Never use floating point.
/// </summary>
public sealed class Money : ValueObject
{
    /// <summary>
    /// Signed quantity in the currency's minor units at full precision.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Currency of this amount.
    /// </summary>
    public CurrencyCode Currency { get; }

    private Money(decimal amount, CurrencyCode currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Creates a money value.
    /// </summary>
    /// <param name="amount">Signed decimal amount.</param>
    /// <param name="currency">Currency code.</param>
    public static Money Create(decimal amount, CurrencyCode currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        return new Money(amount, currency);
    }

    /// <summary>
    /// Creates money from a raw ISO code string.
    /// </summary>
    public static Money Create(decimal amount, string currencyCode) =>
        Create(amount, CurrencyCode.Create(currencyCode));

    /// <summary>
    /// Negates the amount, keeping currency.
    /// </summary>
    public Money Negate() => new(-Amount, Currency);

    /// <summary>
    /// Adds two amounts in the same currency.
    /// </summary>
    public static Money Add(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (left.Currency != right.Currency)
            throw new ArgumentException("Cannot add money in different currencies.", nameof(right));

        return new Money(left.Amount + right.Amount, left.Currency);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents() => [Amount, Currency];

    /// <inheritdoc />
    public override string ToString() => $"{Amount} {Currency}";
}