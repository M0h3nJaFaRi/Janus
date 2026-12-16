using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Detects recurring transaction patterns for suggestions only (ING-04).</summary>
public static class RecurringTransactionPatternDetector
{
    public sealed record TransactionSlice(
        Guid TransactionId,
        DateOnly OccurredOn,
        decimal Amount,
        LedgerTransactionKind Kind,
        ulong PrimaryAccountId,
        ulong CounterAccountId,
        string? Memo);

    public sealed record SuggestionDraft(
        string PatternKey,
        LedgerTransactionKind Kind,
        ulong PrimaryAccountId,
        ulong CounterAccountId,
        string? Memo,
        decimal TypicalAmount,
        int CadenceDays,
        int OccurrenceCount,
        DateOnly LastOccurredOn,
        DateOnly NextPredictedOn);

    public static IReadOnlyList<SuggestionDraft> Detect(
        IReadOnlyList<TransactionSlice> transactions,
        int minimumOccurrences = 3,
        decimal amountToleranceRatio = 0.05m,
        int cadenceToleranceDays = 3)
    {
        ArgumentNullException.ThrowIfNull(transactions);

        var groups = transactions
            .GroupBy(t => BuildPatternKey(t.Kind, t.PrimaryAccountId, t.CounterAccountId, t.Memo))
            .Where(g => g.Count() >= minimumOccurrences);

        var results = new List<SuggestionDraft>();

        foreach (var group in groups)
        {
            var ordered = group.OrderBy(t => t.OccurredOn).ToList();
            var intervals = new List<int>();
            for (var i = 1; i < ordered.Count; i++)
                intervals.Add(ordered[i].OccurredOn.DayNumber - ordered[i - 1].OccurredOn.DayNumber);

            if (intervals.Count == 0)
                continue;

            var cadence = (int)Math.Round(intervals.Average());
            if (cadence <= 0)
                continue;

            if (intervals.Any(d => Math.Abs(d - cadence) > cadenceToleranceDays))
                continue;

            var amounts = ordered.Select(t => t.Amount).ToList();
            var median = Median(amounts);
            if (median <= 0m)
                continue;

            if (amounts.Any(a => Math.Abs(a - median) / median > amountToleranceRatio))
                continue;

            var last = ordered[^1];
            results.Add(new SuggestionDraft(
                group.Key,
                last.Kind,
                last.PrimaryAccountId,
                last.CounterAccountId,
                last.Memo,
                median,
                cadence,
                ordered.Count,
                last.OccurredOn,
                last.OccurredOn.AddDays(cadence)));
        }

        return results;
    }

    internal static string BuildPatternKey(
        LedgerTransactionKind kind,
        ulong primaryAccountId,
        ulong counterAccountId,
        string? memo) =>
        $"{(byte)kind}:{primaryAccountId}:{counterAccountId}:{NormalizeMemo(memo)}";

    private static string NormalizeMemo(string? memo) =>
        string.IsNullOrWhiteSpace(memo) ? string.Empty : memo.Trim().ToLowerInvariant();

    private static decimal Median(IReadOnlyList<decimal> values)
    {
        var sorted = values.OrderBy(v => v).ToList();
        var mid = sorted.Count / 2;
        return sorted.Count % 2 == 1
            ? sorted[mid]
            : (sorted[mid - 1] + sorted[mid]) / 2m;
    }
}