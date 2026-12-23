using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Splits an expense total by rational share weights (CPT-04).</summary>
public static class ExpenseShareAllocationCalculator
{
    public sealed record ShareWeight(Guid CounterpartyId, int Numerator, int Denominator);

    public sealed record Allocation(Guid CounterpartyId, Money Owed);

    public static IReadOnlyList<Allocation> Allocate(Money total, IReadOnlyList<ShareWeight> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        if (weights.Count == 0)
            throw new ArgumentException("At least one share weight is required.", nameof(weights));

        foreach (var w in weights)
        {
            if (w.Numerator <= 0)
                throw new ArgumentException("Share numerator must be positive.");
            if (w.Denominator <= 0)
                throw new ArgumentException("Share denominator must be positive.");
        }

        var currency = total.Currency;
        var weightSum = weights.Sum(w => (decimal)w.Numerator / w.Denominator);
        if (weightSum <= 0)
            throw new InvalidOperationException("Share weights must sum to a positive value.");

        var raw = weights.Select(w =>
        {
            var portion = total.Amount * ((decimal)w.Numerator / w.Denominator) / weightSum;
            return (w.CounterpartyId, Portion: portion);
        }).ToList();

        var rounded = raw
            .Select(r => (r.CounterpartyId, Amount: Math.Round(r.Portion, 4, MidpointRounding.AwayFromZero)))
            .ToList();

        var drift = total.Amount - rounded.Sum(r => r.Amount);
        if (drift != 0)
        {
            var idx = rounded
                .Select((r, i) => (i, r.Amount))
                .OrderByDescending(x => x.Amount)
                .First().i;
            var fix = rounded[idx];
            rounded[idx] = (fix.CounterpartyId, fix.Amount + drift);
        }

        return rounded.Select(r => new Allocation(r.CounterpartyId, Money.Create(r.Amount, currency))).ToList();
    }
}