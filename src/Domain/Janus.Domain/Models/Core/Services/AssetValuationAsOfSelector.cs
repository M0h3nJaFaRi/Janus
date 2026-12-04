using Janus.Domain.Models.Core.Aggregate.Assets.Entities;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Selects the active valuation on a civil as-of date (ADR 0013).</summary>
public static class AssetValuationAsOfSelector
{
    /// <summary>Returns the valuation effective on or before <paramref name="asOf"/>, or null.</summary>
    public static AssetValuation? Select(
        IEnumerable<AssetValuation> valuations,
        DateOnly asOf,
        DateTimeOffset? referenceCreatedAtUtc = null)
    {
        ArgumentNullException.ThrowIfNull(valuations);

        var candidates = valuations
            .Where(v => v.EffectiveOn <= asOf)
            .OrderByDescending(v => v.EffectiveOn)
            .ThenByDescending(v => referenceCreatedAtUtc ?? v.CreatedAt)
            .ToList();

        return candidates.FirstOrDefault();
    }
}