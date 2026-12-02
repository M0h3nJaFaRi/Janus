using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries;

/// <summary>
/// Pure validation for double-entry balance rules (ADR 0003, M0-spec §5.1).
/// </summary>
public static class JournalEntryBalance
{
    /// <summary>
    /// Outcome of evaluating posted-entry balance rules.
    /// </summary>
    /// <param name="IsBalanced">True when all invariants pass.</param>
    /// <param name="ViolationCode">Machine-readable code when unbalanced.</param>
    /// <param name="Message">Human-readable detail when unbalanced.</param>
    public sealed record Evaluation(bool IsBalanced, string? ViolationCode, string? Message);

    /// <summary>
    /// Evaluates posted-entry invariants without throwing (integrity jobs).
    /// </summary>
    public static Evaluation Evaluate(IReadOnlyList<JournalLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);

        if (lines.Count < 2)
        {
            return new Evaluation(
                false,
                "TooFewLines",
                "A posted journal entry must have at least two lines.");
        }

        var currencies = lines.Select(l => l.CurrencyCode).Distinct(StringComparer.Ordinal).ToArray();

        if (currencies.Length == 1)
        {
            var sum = lines.Sum(l => l.SignedAmount);
            if (sum != 0m)
            {
                return new Evaluation(
                    false,
                    "UnbalancedAmount",
                    $"Journal lines must sum to zero in {currencies[0]}; actual sum is {sum}.");
            }

            return new Evaluation(true, null, null);
        }

        if (lines.Any(l => l.FunctionalAmount is null))
        {
            return new Evaluation(
                false,
                "MissingFunctionalAmount",
                "Multi-currency entries require functional amounts in ledger base currency on every line.");
        }

        var functionalSum = lines.Sum(l => l.FunctionalAmount!.Value);
        if (functionalSum != 0m)
        {
            return new Evaluation(
                false,
                "UnbalancedFunctionalAmount",
                $"Functional amounts must sum to zero; actual sum is {functionalSum}.");
        }

        return new Evaluation(true, null, null);
    }

    /// <summary>
    /// Ensures posted-entry invariants: at least two lines and zero net amount in the valuation basis.
    /// </summary>
    /// <param name="lines">Lines belonging to one entry.</param>
    /// <exception cref="ArgumentException">Fewer than two lines or unbalanced amounts.</exception>
    public static void EnsurePostedBalance(IReadOnlyList<JournalLine> lines)
    {
        var evaluation = Evaluate(lines);
        if (!evaluation.IsBalanced)
            throw new ArgumentException(evaluation.Message, nameof(lines));
    }
}