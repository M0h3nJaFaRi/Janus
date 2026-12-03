using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.SpendingByCategory;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Reporting;

public static class LedgerReportAggregator
{
    public const string UncategorizedCategoryName = "Uncategorized";

    public static SpendingByCategoryReportDto BuildSpendingByCategory(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        IReadOnlyList<ExpenseAllocationRow> rows)
    {
        var grouped = rows
            .GroupBy(r =>
            {
                var jalali = JalaliCalendarConversion.ToJalali(r.OccurredOn);
                return new
                {
                    jalali.Year,
                    jalali.Month,
                    r.CategoryId,
                    CategoryName = r.CategoryName ?? UncategorizedCategoryName,
                    r.CurrencyCode,
                };
            })
            .Select(g => new SpendingByCategoryMonthRowDto(
                g.Key.Year,
                g.Key.Month,
                g.Key.CategoryId,
                g.Key.CategoryName,
                g.Key.CurrencyCode,
                g.Sum(x => x.Amount)))
            .OrderBy(r => r.JalaliYear)
            .ThenBy(r => r.JalaliMonth)
            .ThenBy(r => r.CategoryName)
            .ToList();

        return new SpendingByCategoryReportDto(ledgerId, from, to, currencyCode, grouped);
    }

    public static IncomeVsExpenseReportDto BuildIncomeVsExpense(
        Guid ledgerId,
        DateOnly from,
        DateOnly to,
        string? currencyCode,
        IReadOnlyList<IncomeExpenseMovementRow> rows)
    {
        var grouped = rows
            .GroupBy(r =>
            {
                var jalali = JalaliCalendarConversion.ToJalali(r.OccurredOn);
                return new { jalali.Year, jalali.Month, r.CurrencyCode };
            })
            .Select(g =>
            {
                var income = g.Where(x => x.IsIncome).Sum(x => x.Amount);
                var expense = g.Where(x => !x.IsIncome).Sum(x => x.Amount);
                return new IncomeVsExpenseMonthRowDto(
                    g.Key.Year,
                    g.Key.Month,
                    g.Key.CurrencyCode,
                    income,
                    expense,
                    income - expense);
            })
            .OrderBy(r => r.JalaliYear)
            .ThenBy(r => r.JalaliMonth)
            .ThenBy(r => r.CurrencyCode)
            .ToList();

        return new IncomeVsExpenseReportDto(ledgerId, from, to, currencyCode, grouped);
    }
}