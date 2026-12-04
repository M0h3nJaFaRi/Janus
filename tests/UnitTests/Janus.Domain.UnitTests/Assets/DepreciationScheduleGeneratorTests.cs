using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Services;
using Xunit;

namespace Janus.Domain.UnitTests.Assets;

public sealed class DepreciationScheduleGeneratorTests
{
    [Fact]
    public void Straight_line_spreads_depreciable_basis_minus_salvage_evenly()
    {
        var rows = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.StraightLine,
            depreciableBasis: 12_000m,
            salvageValue: 0m,
            lifeMonths: 12,
            decliningBalanceMultiplier: 0m,
            startOn: new DateOnly(2026, 1, 15));

        Assert.Equal(12, rows.Count);
        Assert.All(rows, r => Assert.Equal(1000m, r.DepreciationAmount));
        Assert.Equal(0m, rows[^1].ClosingBookValue);
        Assert.Equal(new DateOnly(2026, 1, 31), rows[0].PeriodEndOn);
        Assert.Equal(new DateOnly(2026, 12, 31), rows[^1].PeriodEndOn);
    }

    [Fact]
    public void Straight_line_last_period_absorbs_rounding_to_salvage()
    {
        var rows = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.StraightLine,
            depreciableBasis: 10_000m,
            salvageValue: 1m,
            lifeMonths: 3,
            decliningBalanceMultiplier: 0m,
            startOn: new DateOnly(2026, 1, 1));

        Assert.Equal(9_999m, rows.Sum(r => r.DepreciationAmount));
        Assert.Equal(1m, rows[^1].ClosingBookValue);
    }

    [Fact]
    public void Declining_balance_double_rate_reduces_book_faster_than_straight_line()
    {
        const decimal basis = 10_000m;
        const decimal salvage = 0m;
        const int life = 12;

        var straight = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.StraightLine,
            basis,
            salvage,
            life,
            0m,
            new DateOnly(2026, 1, 1));

        var declining = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.DecliningBalance,
            basis,
            salvage,
            life,
            decliningBalanceMultiplier: 2m,
            new DateOnly(2026, 1, 1));

        Assert.True(declining[0].DepreciationAmount > straight[0].DepreciationAmount);
        Assert.Equal(0m, declining[^1].ClosingBookValue);
    }

    [Fact]
    public void Same_inputs_produce_identical_rows()
    {
        var a = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.StraightLine,
            5_000m,
            500m,
            10,
            0m,
            new DateOnly(2026, 3, 10));

        var b = DepreciationScheduleGenerator.Generate(
            DepreciationMethod.StraightLine,
            5_000m,
            500m,
            10,
            0m,
            new DateOnly(2026, 3, 10));

        Assert.Equal(a.Count, b.Count);
        for (var i = 0; i < a.Count; i++)
        {
            Assert.Equal(a[i].PeriodIndex, b[i].PeriodIndex);
            Assert.Equal(a[i].PeriodEndOn, b[i].PeriodEndOn);
            Assert.Equal(a[i].DepreciationAmount, b[i].DepreciationAmount);
            Assert.Equal(a[i].ClosingBookValue, b[i].ClosingBookValue);
        }
    }
}