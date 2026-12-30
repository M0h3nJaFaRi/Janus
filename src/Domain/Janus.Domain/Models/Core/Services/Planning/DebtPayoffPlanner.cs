namespace Janus.Domain.Models.Core.Services.Planning;

/// <summary>PLN-03 snowball and avalanche payoff projections.</summary>
public static class DebtPayoffPlanner
{
    public enum Strategy : byte
    {
        Snowball = 1,
        Avalanche = 2,
    }

    public sealed record DebtLine(string Name, decimal Balance, decimal AnnualRatePercent, decimal MinimumPayment);

    public sealed record MonthSnapshot(int MonthIndex, IReadOnlyList<decimal> RemainingBalances, decimal TotalPaid);

    public sealed record Result(
        Strategy StrategyUsed,
        DateOnly ProjectedDebtFreeOn,
        int MonthsToDebtFree,
        IReadOnlyList<MonthSnapshot> Timeline);

    public static Result Plan(
        Strategy strategy,
        IReadOnlyList<DebtLine> debts,
        DateOnly startOn,
        decimal extraPaymentPerMonth = 0m)
    {
        ArgumentNullException.ThrowIfNull(debts);
        if (debts.Count == 0)
            return new Result(strategy, startOn, 0, []);

        var working = debts.Select(d => new MutableDebt(d.Name, d.Balance, d.AnnualRatePercent, d.MinimumPayment)).ToList();
        var timeline = new List<MonthSnapshot>();
        var month = 0;
        var cursor = startOn;

        while (working.Any(d => d.Balance > 0.01m) && month < 600)
        {
            month++;
            var totalPaid = 0m;
            var availableExtra = extraPaymentPerMonth;

            foreach (var debt in working.Where(d => d.Balance > 0m))
            {
                var monthlyRate = debt.AnnualRatePercent / 100m / 12m;
                var interest = Math.Round(debt.Balance * monthlyRate, 4, MidpointRounding.ToEven);
                var payment = Math.Min(debt.Balance + interest, debt.MinimumPayment + interest);
                debt.Balance = Math.Round(debt.Balance + interest - payment, 4, MidpointRounding.ToEven);
                totalPaid += payment;
            }

            var target = strategy == Strategy.Snowball
                ? working.Where(d => d.Balance > 0m).OrderBy(d => d.Balance).FirstOrDefault()
                : working.Where(d => d.Balance > 0m).OrderByDescending(d => d.AnnualRatePercent).FirstOrDefault();

            if (target is not null && availableExtra > 0m)
            {
                var applied = Math.Min(availableExtra, target.Balance);
                target.Balance -= applied;
                totalPaid += applied;
            }

            timeline.Add(new MonthSnapshot(month, working.Select(d => d.Balance).ToList(), totalPaid));
            cursor = cursor.AddMonths(1);
        }

        return new Result(strategy, cursor, month, timeline);
    }

    private sealed class MutableDebt(string name, decimal balance, decimal annualRatePercent, decimal minimumPayment)
    {
        public string Name { get; } = name;
        public decimal AnnualRatePercent { get; } = annualRatePercent;
        public decimal MinimumPayment { get; } = minimumPayment;
        public decimal Balance { get; set; } = balance;
    }
}