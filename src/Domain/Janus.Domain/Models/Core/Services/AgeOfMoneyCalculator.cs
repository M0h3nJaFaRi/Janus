namespace Janus.Domain.Models.Core.Services;

/// <summary>BUD-11 age of money via FIFO matching of inflows to outflows.</summary>
public static class AgeOfMoneyCalculator
{
    public sealed record Flow(DateOnly On, decimal Amount);

    public sealed record Result(int AgeOfMoneyDays, decimal UnmatchedOutflow, decimal UnmatchedInflow);

    public static Result Compute(IReadOnlyList<Flow> inflows, IReadOnlyList<Flow> outflows)
    {
        ArgumentNullException.ThrowIfNull(inflows);
        ArgumentNullException.ThrowIfNull(outflows);

        var inQueue = inflows
            .Where(f => f.Amount > 0m)
            .OrderBy(f => f.On)
            .Select(f => new QueueEntry(f.On, f.Amount))
            .ToList();

        var totalMatchedDays = 0m;
        var matchedAmount = 0m;
        var unmatchedOut = 0m;

        foreach (var outflow in outflows.Where(f => f.Amount > 0m).OrderBy(f => f.On))
        {
            var remaining = outflow.Amount;
            while (remaining > 0m && inQueue.Count > 0)
            {
                var head = inQueue[0];
                var take = Math.Min(remaining, head.Amount);
                var days = outflow.On.DayNumber - head.On.DayNumber;
                totalMatchedDays += days * take;
                matchedAmount += take;
                remaining -= take;
                head.Amount -= take;
                if (head.Amount <= 0m)
                    inQueue.RemoveAt(0);
            }

            unmatchedOut += remaining;
        }

        var unmatchedIn = inQueue.Sum(x => x.Amount);
        var ageDays = matchedAmount <= 0m
            ? 0
            : (int)Math.Round(totalMatchedDays / matchedAmount, MidpointRounding.ToEven);

        return new Result(ageDays, unmatchedOut, unmatchedIn);
    }

    private sealed class QueueEntry(DateOnly on, decimal amount)
    {
        public DateOnly On { get; } = on;
        public decimal Amount { get; set; } = amount;
    }
}