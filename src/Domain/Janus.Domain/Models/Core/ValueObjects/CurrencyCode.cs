using System.Text.RegularExpressions;
using Common.Domain.Core;

namespace Janus.Domain.Models.Core.ValueObjects;

/// <summary>
/// ISO 4217 three-letter currency identifier (ADR 0001).
/// </summary>
public sealed partial class CurrencyCode : ValueObject
{
    /// <summary>
    /// Uppercase ISO code (e.g. IRR, USD).
    /// </summary>
    public string Value { get; }

    private CurrencyCode(string value) => Value = value;

    /// <summary>
    /// Creates a validated currency code.
    /// </summary>
    /// <param name="code">Raw code; trimmed and uppercased.</param>
    /// <returns>A <see cref="CurrencyCode"/> instance.</returns>
    /// <exception cref="ArgumentException">Code is not three Latin letters.</exception>
    public static CurrencyCode Create(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        var normalized = code.Trim().ToUpperInvariant();
        if (!IsoCodePattern().IsMatch(normalized))
            throw new ArgumentException("Currency code must be exactly three ISO 4217 letters.", nameof(code));

        return new CurrencyCode(normalized);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents() => [Value];

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex IsoCodePattern();
}