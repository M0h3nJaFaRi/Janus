using Janus.Application.Reporting;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods;

namespace Janus.Application.UnitTests.Reporting;

public sealed class BudgetPeriodComparisonBuilderTests
{
    [Fact]
    public void Build_computes_deltas_against_first_requested_period()
    {
        var ledgerId = Guid.CreateVersion7();
        var periodA = BudgetPeriod.CreateJalaliMonth(Guid.CreateVersion7(), ledgerId, 1403, 1);
        var periodB = BudgetPeriod.CreateJalaliMonth(Guid.CreateVersion7(), ledgerId, 1403, 2);

        var planned = new Dictionary<Guid, decimal>
        {
            [periodA.Id] = 1_000m,
            [periodB.Id] = 1_200m,
        };

        var movements = new List<IncomeExpenseMovementRow>
        {
            new(periodA.StartOn, 500m, "IRR", true),
            new(periodA.StartOn, 200m, "IRR", false),
            new(periodB.StartOn, 700m, "IRR", true),
            new(periodB.StartOn, 400m, "IRR", false),
        };

        var report = BudgetPeriodComparisonBuilder.Build(
            ledgerId,
            "IRR",
            [periodA, periodB],
            planned,
            movements);

        Assert.Equal(periodA.Id, report.BaselinePeriodId);
        Assert.Equal(2, report.Periods.Count);

        var baseline = report.Periods[0];
        Assert.True(baseline.IsBaseline);
        Assert.Null(baseline.DeltaFromBaseline);
        Assert.Equal(500m, baseline.Income);
        Assert.Equal(200m, baseline.Expense);
        Assert.Equal(300m, baseline.Net);
        Assert.Equal(800m, baseline.BudgetVariance);

        var compared = report.Periods[1];
        Assert.False(compared.IsBaseline);
        Assert.NotNull(compared.DeltaFromBaseline);
        Assert.Equal(200m, compared.DeltaFromBaseline!.Income);
        Assert.Equal(200m, compared.DeltaFromBaseline.Expense);
        Assert.Equal(200m, compared.DeltaFromBaseline.BudgetPlanned);
    }
}