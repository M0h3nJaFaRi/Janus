using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries;

/// <summary>
/// Pure validation for double-entry balance rules (ADR 0003, M0-spec §5.1).
/// </summary>
public static class JournalEntryBalance
{
    /// <summary>
    /// Ensures posted-entry invariants: at least two lines and zero net amount in the valuation basis.
    /// </summary>
    /// <param name="lines">Lines belonging to one entry.</param>
    /// <exception cref="ArgumentException">Fewer than two lines or unbalanced amounts.</exception>
    public static void EnsurePostedBalance(IReadOnlyList<JournalLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count < 2)
            throw new ArgumentException("A posted journal entry must have at least two lines.", nameof(lines));

        var currencies = lines.Select(l => l.CurrencyCode).Distinct(StringComparer.Ordinal).ToArray();

        if (currencies.Length == 1)
        {
            var sum = lines.Sum(l => l.SignedAmount);
            if (sum != 0m)
                throw new ArgumentException(
                    $"Journal lines must sum to zero in {currencies[0]}; actual sum is {sum}.",
                    nameof(lines));
            return;
        }

        if (lines.Any(l => l.FunctionalAmount is null))
            throw new ArgumentException(
                "Multi-currency entries require functional amounts in ledger base currency on every line.",
                nameof(lines));

        var functionalSum = lines.Sum(l => l.FunctionalAmount!.Value);
        if (functionalSum != 0m)
            throw new ArgumentException(
                $"Functional amounts must sum to zero; actual sum is {functionalSum}.",
                nameof(lines));
    }
}