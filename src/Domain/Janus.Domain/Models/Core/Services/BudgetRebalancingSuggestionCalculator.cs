namespace Janus.Domain.Models.Core.Services;

/// <summary>BUD-10 suggests moving budget from under-used categories to over-cap categories.</summary>
public static class BudgetRebalancingSuggestionCalculator
{
    public sealed record CategorySnapshot(Guid CategoryId, string Name, decimal Planned, decimal Spent);

    public sealed record Suggestion(Guid FromCategoryId, Guid ToCategoryId, decimal SuggestedMoveAmount, string Rationale);

    public static IReadOnlyList<Suggestion> Suggest(IReadOnlyList<CategorySnapshot> categories, decimal minSurplusToSuggest = 1m)
    {
        ArgumentNullException.ThrowIfNull(categories);
        var donors = categories
            .Select(c =>
            {
                var remaining = c.Planned - c.Spent;
                return new { c.CategoryId, c.Name, Remaining = remaining };
            })
            .Where(x => x.Remaining >= minSurplusToSuggest)
            .OrderByDescending(x => x.Remaining)
            .ToList();

        var receivers = categories
            .Select(c =>
            {
                var over = c.Spent - c.Planned;
                return new { c.CategoryId, c.Name, Over = over };
            })
            .Where(x => x.Over >= minSurplusToSuggest)
            .OrderByDescending(x => x.Over)
            .ToList();

        var suggestions = new List<Suggestion>();
        foreach (var receiver in receivers)
        {
            foreach (var donor in donors)
            {
                if (donor.CategoryId == receiver.CategoryId)
                    continue;

                var move = Math.Min(donor.Remaining, receiver.Over);
                if (move < minSurplusToSuggest)
                    continue;

                suggestions.Add(new Suggestion(
                    donor.CategoryId,
                    receiver.CategoryId,
                    Math.Round(move, 4, MidpointRounding.ToEven),
                    $"Move surplus from {donor.Name} to cover overspend in {receiver.Name}."));
                break;
            }
        }

        return suggestions;
    }
}