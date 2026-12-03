using Janus.Application.Reporting;
using Janus.Application.Reporting.Ports;

namespace Janus.Application.UnitTests.Reporting;

public sealed class LedgerReportAggregatorTests
{
    private static readonly Guid LedgerId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid FoodCategoryId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    [Fact]
    public void BuildSpendingByCategory_groups_by_jalali_month_and_category()
    {
        var from = new DateOnly(2025, 3, 1);
        var to = new DateOnly(2025, 3, 31);
        var rows = new List<ExpenseAllocationRow>
        {
            new(Guid.NewGuid(), new DateOnly(2025, 3, 21), 100m, "IRR", FoodCategoryId, "Food"),
            new(Guid.NewGuid(), new DateOnly(2025, 3, 25), 50m, "IRR", null, null),
        };

        var report = LedgerReportAggregator.BuildSpendingByCategory(LedgerId, from, to, "IRR", rows);

        Assert.Equal(2, report.Rows.Count);
        Assert.Contains(report.Rows, r => r.JalaliYear == 1404 && r.JalaliMonth == 1 && r.CategoryName == "Food" && r.Amount == 100m);
        Assert.Contains(report.Rows, r => r.CategoryName == LedgerReportAggregator.UncategorizedCategoryName && r.Amount == 50m);
    }

    [Fact]
    public void BuildIncomeVsExpense_computes_net_by_jalali_month()
    {
        var from = new DateOnly(2025, 3, 1);
        var to = new DateOnly(2025, 3, 31);
        var rows = new List<IncomeExpenseMovementRow>
        {
            new(new DateOnly(2025, 3, 21), 200m, "IRR", true),
            new(new DateOnly(2025, 3, 25), 80m, "IRR", false),
        };

        var report = LedgerReportAggregator.BuildIncomeVsExpense(LedgerId, from, to, "IRR", rows);

        var row = Assert.Single(report.Rows);
        Assert.Equal(1404, row.JalaliYear);
        Assert.Equal(1, row.JalaliMonth);
        Assert.Equal(200m, row.Income);
        Assert.Equal(80m, row.Expense);
        Assert.Equal(120m, row.Net);
    }
}