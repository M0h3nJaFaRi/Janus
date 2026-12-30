namespace Janus.Domain.Models.Core.Services.Planning;

/// <summary>
/// PLN-01 safe-to-spend: (liquid − obligations before next income − mandatory budget remaining) ÷ days until income.
/// All amounts are in one functional currency.
/// </summary>
public static class SafeToSpendCalculator
{
    public sealed record Input(
        decimal LiquidBalance,
        decimal ObligationsDueBeforeNextIncome,
        decimal MandatoryBudgetRemaining,
        int DaysUntilNextIncome);

    public sealed record Result(
        decimal DailyAllowance,
        decimal TotalAvailable,
        int DaysUntilNextIncome,
        string FormulaDescription);

    public static Result Compute(Input input)
    {
        if (input.DaysUntilNextIncome <= 0)
        {
            var total = input.LiquidBalance - input.ObligationsDueBeforeNextIncome - input.MandatoryBudgetRemaining;
            return new Result(0m, total, 0, "Days until income is zero; daily allowance is not defined.");
        }

        var available = input.LiquidBalance - input.ObligationsDueBeforeNextIncome - input.MandatoryBudgetRemaining;
        var daily = Math.Round(available / input.DaysUntilNextIncome, 4, MidpointRounding.ToEven);
        return new Result(
            daily,
            available,
            input.DaysUntilNextIncome,
            "(liquidBalance - obligationsDueBeforeNextIncome - mandatoryBudgetRemaining) / daysUntilNextIncome");
    }
}