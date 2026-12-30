namespace Janus.Domain.Models.Core.Services.Planning;

/// <summary>PLN-05 trailing average of irregular income samples.</summary>
public static class IrregularIncomeSmoother
{
    public static decimal ComputeSmoothedMonthlyIncome(IReadOnlyList<decimal> recentMonthlyIncomes, int windowMonths = 6)
    {
        ArgumentNullException.ThrowIfNull(recentMonthlyIncomes);
        if (recentMonthlyIncomes.Count == 0 || windowMonths <= 0)
            return 0m;

        var take = recentMonthlyIncomes.TakeLast(Math.Min(windowMonths, recentMonthlyIncomes.Count)).ToList();
        return Math.Round(take.Sum() / take.Count, 4, MidpointRounding.ToEven);
    }
}