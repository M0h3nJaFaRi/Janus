namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Currency-scoped rounding at posting boundaries (ADR 0001).
/// </summary>
public static class MoneyRounding
{
    /// <summary>
    /// Rounds to the currency minor-unit scale using banker's rounding.
    /// </summary>
    public static decimal RoundAtBoundary(decimal amount, byte decimalPlaces)
    {
        if (decimalPlaces > 8)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

        return Math.Round(amount, decimalPlaces, MidpointRounding.ToEven);
    }
}