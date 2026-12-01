using Common.Domain.Core;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;

/// <summary>
/// Human-readable ledger title validated for length and content (IDN-02).
/// </summary>
public sealed class LedgerName : ValueObject
{
    /// <summary>
    /// The normalized display name (trimmed, max 200 characters).
    /// </summary>
    public string Value { get; }

    private LedgerName(string value) => Value = value;

    /// <summary>
    /// Creates a ledger name from user input after validation.
    /// </summary>
    /// <param name="value">Proposed name.</param>
    /// <returns>A validated <see cref="LedgerName"/>.</returns>
    /// <exception cref="ArgumentException">Name is empty or too long.</exception>
    public static LedgerName Create(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var trimmed = value.Trim();
        if (trimmed.Length > 200)
            throw new ArgumentException("Ledger name must be at most 200 characters.", nameof(value));

        return new LedgerName(trimmed);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents() => [Value];

    /// <inheritdoc />
    public override string ToString() => Value;
}