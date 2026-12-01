using Common.Domain.Core;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;

/// <summary>
/// Human-readable ledger title (IDN-02).
/// </summary>
public sealed class LedgerName : ValueObject
{
    public string Value { get; }

    private LedgerName(string value) => Value = value;

    public static LedgerName Create(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var trimmed = value.Trim();
        if (trimmed.Length > 200)
            throw new ArgumentException("Ledger name must be at most 200 characters.", nameof(value));

        return new LedgerName(trimmed);
    }

    protected override IEnumerable<object?> GetEqualityComponents() => [Value];

    public override string ToString() => Value;
}