using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Duplicate window and category amount anomaly detection (ING-06).</summary>
public static class IngestionAnomalyDetector
{
    public sealed record AmountObservation(Guid TransactionId, Guid? CategoryId, decimal Amount, DateOnly OccurredOn);

    public sealed record DuplicateCandidate(
        Guid TransactionId,
        Guid OtherTransactionId,
        DateOnly OccurredOn,
        decimal Amount);

    public sealed record AmountAnomalyCandidate(
        Guid TransactionId,
        Guid? CategoryId,
        decimal Amount,
        decimal CategoryMedian,
        decimal Mad);

    public static IReadOnlyList<DuplicateCandidate> FindDuplicates(
        IReadOnlyList<AmountObservation> observations,
        int windowDays = 3)
    {
        var list = new List<DuplicateCandidate>();
        var ordered = observations.OrderBy(o => o.OccurredOn).ThenBy(o => o.TransactionId).ToList();

        for (var i = 0; i < ordered.Count; i++)
        {
            for (var j = i + 1; j < ordered.Count; j++)
            {
                var a = ordered[i];
                var b = ordered[j];
                if (b.OccurredOn.DayNumber - a.OccurredOn.DayNumber > windowDays)
                    break;

                if (a.Amount == b.Amount)
                {
                    list.Add(new DuplicateCandidate(b.TransactionId, a.TransactionId, b.OccurredOn, b.Amount));
                }
            }
        }

        return list;
    }

    public static IReadOnlyList<AmountAnomalyCandidate> FindCategoryAmountAnomalies(
        IReadOnlyList<AmountObservation> observations,
        decimal madMultiplier = 3.5m)
    {
        var results = new List<AmountAnomalyCandidate>();

        foreach (var group in observations.Where(o => o.CategoryId is not null).GroupBy(o => o.CategoryId!.Value))
        {
            var amounts = group.Select(g => g.Amount).ToList();
            var median = RobustStatistics.Median(amounts);
            var mad = RobustStatistics.MedianAbsoluteDeviation(amounts, median);
            if (mad == 0m)
                continue;

            foreach (var row in group)
            {
                if (Math.Abs(row.Amount - median) > madMultiplier * mad)
                {
                    results.Add(new AmountAnomalyCandidate(
                        row.TransactionId,
                        row.CategoryId,
                        row.Amount,
                        median,
                        mad));
                }
            }
        }

        return results;
    }

    public static decimal SignedAmountForLiquidAccount(LedgerTransactionKind kind, decimal amount) =>
        kind switch
        {
            LedgerTransactionKind.Income => amount,
            LedgerTransactionKind.Expense => -amount,
            LedgerTransactionKind.Transfer => amount,
            _ => amount,
        };
}