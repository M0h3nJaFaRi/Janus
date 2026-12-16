namespace Janus.Domain.Models.Core.Services;

/// <summary>Suggests alias mappings from unmapped memo strings (LED-14).</summary>
public static class PayeeAliasSuggester
{
    public sealed record MemoObservation(string MemoText, int OccurrenceCount);

    public sealed record Suggestion(string AliasText, int OccurrenceCount, Guid? ExistingPayeeId);

    public static IReadOnlyList<Suggestion> Suggest(
        IReadOnlyList<MemoObservation> memos,
        IReadOnlyDictionary<string, Guid> aliasNormalizedToPayeeId,
        IReadOnlyDictionary<string, Guid> payeeNormalizedToPayeeId)
    {
        ArgumentNullException.ThrowIfNull(memos);
        ArgumentNullException.ThrowIfNull(aliasNormalizedToPayeeId);
        ArgumentNullException.ThrowIfNull(payeeNormalizedToPayeeId);

        var result = new List<Suggestion>();

        foreach (var memo in memos)
        {
            if (string.IsNullOrWhiteSpace(memo.MemoText))
                continue;

            var normalized = PayeeTextNormalizer.Normalize(memo.MemoText);
            if (normalized.Length == 0)
                continue;

            if (aliasNormalizedToPayeeId.ContainsKey(normalized))
                continue;

            Guid? existingPayeeId = payeeNormalizedToPayeeId.TryGetValue(normalized, out var payeeId) ? payeeId : null;
            result.Add(new Suggestion(memo.MemoText.Trim(), memo.OccurrenceCount, existingPayeeId));
        }

        return result
            .OrderByDescending(s => s.OccurrenceCount)
            .ThenBy(s => s.AliasText, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}