namespace Janus.Domain.Models.Core.Services;

/// <summary>Carry-forward selection for civil-date quote rows (ADR 0013 / AST-08).</summary>
public static class DatedQuoteSelection
{
    /// <summary>
    /// Picks the row with maximum <paramref name="effectiveOn"/> where <c>effectiveOn &lt;= asOf</c>,
    /// breaking ties with maximum <paramref name="createdAtUtc"/>.
    /// </summary>
    public static T? SelectAsOf<T>(
        IEnumerable<T> candidates,
        DateOnly asOf,
        Func<T, DateOnly> effectiveOn,
        Func<T, DateTimeOffset> createdAtUtc,
        Func<T, bool>? isActive = null)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(effectiveOn);
        ArgumentNullException.ThrowIfNull(createdAtUtc);

        var active = candidates.Where(r => isActive?.Invoke(r) ?? true)
            .Where(r => effectiveOn(r) <= asOf)
            .ToList();

        if (active.Count == 0)
            return default;

        return active
            .OrderByDescending(effectiveOn)
            .ThenByDescending(createdAtUtc)
            .First();
    }
}