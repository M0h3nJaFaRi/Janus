using Janus.Application.Contracts.Reporting.PeriodComparison;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

namespace Janus.Application.Reporting;

public static class BudgetPeriodComparisonBuilder
{
    public static BudgetPeriodComparisonReportDto Build(
        Guid ledgerId,
        string? currencyCode,
        IReadOnlyList<BudgetPeriod> periodsInRequestOrder,
        IReadOnlyDictionary<Guid, decimal> plannedByPeriod,
        IReadOnlyList<IncomeExpenseMovementRow> movements)
    {
        if (periodsInRequestOrder.Count == 0)
            throw new ArgumentException("At least one period is required.", nameof(periodsInRequestOrder));

        var baseline = periodsInRequestOrder[0];
        var baselineActivity = SummarizePeriod(baseline, movements);
        var baselinePlanned = plannedByPeriod.GetValueOrDefault(baseline.Id);
        var baselineVariance = baselinePlanned - baselineActivity.Expense;

        var rows = new List<BudgetPeriodComparisonRowDto>(periodsInRequestOrder.Count);
        foreach (var period in periodsInRequestOrder)
        {
            var activity = SummarizePeriod(period, movements);
            var planned = plannedByPeriod.GetValueOrDefault(period.Id);
            var variance = planned - activity.Expense;
            var isBaseline = period.Id == baseline.Id;

            rows.Add(new BudgetPeriodComparisonRowDto(
                period.Id,
                period.JalaliYear,
                period.JalaliMonth,
                period.StartOn,
                period.EndOn,
                activity.Income,
                activity.Expense,
                activity.Net,
                planned,
                variance,
                isBaseline,
                isBaseline
                    ? null
                    : new BudgetPeriodComparisonDeltaDto(
                        activity.Income - baselineActivity.Income,
                        activity.Expense - baselineActivity.Expense,
                        activity.Net - baselineActivity.Net,
                        planned - baselinePlanned,
                        variance - baselineVariance)));
        }

        return new BudgetPeriodComparisonReportDto(
            ledgerId,
            currencyCode?.Trim().ToUpperInvariant(),
            baseline.Id,
            rows);
    }

    private static (decimal Income, decimal Expense, decimal Net) SummarizePeriod(
        BudgetPeriod period,
        IReadOnlyList<IncomeExpenseMovementRow> movements)
    {
        var inPeriod = movements.Where(m =>
            m.OccurredOn >= period.StartOn && m.OccurredOn <= period.EndOn);

        var income = inPeriod.Where(m => m.IsIncome).Sum(m => m.Amount);
        var expense = inPeriod.Where(m => !m.IsIncome).Sum(m => m.Amount);
        return (income, expense, income - expense);
    }
}