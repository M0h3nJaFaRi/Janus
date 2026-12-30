namespace Janus.Domain.Models.Core.Services;

/// <summary>RPT-10 transparent weighted health score (0–100) with component breakdown.</summary>
public static class FinancialHealthScoreCalculator
{
    public sealed record Input(
        decimal EmergencyFundMonths,
        decimal BudgetAdherencePercent,
        decimal DebtToIncomePercent,
        decimal SavingsRatePercent);

    public sealed record Component(string Code, string Label, decimal Weight, decimal RawScore, decimal WeightedScore);

    public sealed record Result(decimal TotalScore, IReadOnlyList<Component> Components);

    public static Result Compute(Input input)
    {
        var emergency = ScoreEmergencyFund(input.EmergencyFundMonths);
        var budget = ScoreHigherIsBetter(input.BudgetAdherencePercent, 100m);
        var debt = ScoreLowerIsBetter(input.DebtToIncomePercent, 40m);
        var savings = ScoreHigherIsBetter(input.SavingsRatePercent, 20m);

        var components = new List<Component>
        {
            new("emergency_fund", "Emergency fund coverage", 0.30m, emergency, 0.30m * emergency),
            new("budget_adherence", "Budget adherence", 0.25m, budget, 0.25m * budget),
            new("debt_to_income", "Debt-to-income", 0.25m, debt, 0.25m * debt),
            new("savings_rate", "Savings rate", 0.20m, savings, 0.20m * savings),
        };

        var total = Math.Round(components.Sum(c => c.WeightedScore), 2, MidpointRounding.ToEven);
        return new Result(total, components);
    }

    private static decimal ScoreEmergencyFund(decimal months)
    {
        if (months >= 6m)
            return 100m;
        if (months <= 0m)
            return 0m;
        return Math.Round(months / 6m * 100m, 2, MidpointRounding.ToEven);
    }

    private static decimal ScoreHigherIsBetter(decimal value, decimal target)
    {
        if (target <= 0m)
            return 0m;
        var ratio = Math.Min(1m, value / target);
        return Math.Round(ratio * 100m, 2, MidpointRounding.ToEven);
    }

    private static decimal ScoreLowerIsBetter(decimal value, decimal worstThreshold)
    {
        if (value <= 0m)
            return 100m;
        if (value >= worstThreshold)
            return 0m;
        return Math.Round((1m - value / worstThreshold) * 100m, 2, MidpointRounding.ToEven);
    }
}