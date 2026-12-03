using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class JalaliBudgetPeriodBoundariesTests
{
    [Theory]
    [InlineData(1, 31)]
    [InlineData(2, 31)]
    [InlineData(3, 31)]
    [InlineData(4, 31)]
    [InlineData(5, 31)]
    [InlineData(6, 31)]
    [InlineData(7, 30)]
    [InlineData(8, 30)]
    [InlineData(9, 30)]
    [InlineData(10, 30)]
    [InlineData(11, 30)]
    public void Jalali_month_lengths_1404_first_eleven(int month, int expectedDays)
    {
        Assert.Equal(expectedDays, JalaliBudgetPeriodBoundaries.DaysInJalaliMonth(1404, month));
    }

    [Fact]
    public void Esfand_1403_has_30_days_leap_year()
    {
        Assert.Equal(30, JalaliBudgetPeriodBoundaries.DaysInJalaliMonth(1403, 12));
    }

    [Fact]
    public void Esfand_1402_has_29_days_common_year()
    {
        Assert.Equal(29, JalaliBudgetPeriodBoundaries.DaysInJalaliMonth(1402, 12));
    }

    [Fact]
    public void Farvardin_1404_starts_on_norooz()
    {
        var bounds = JalaliBudgetPeriodBoundaries.ForJalaliMonth(1404, 1);
        Assert.Equal(new DateOnly(2025, 3, 21), bounds.StartInclusive);
        Assert.Equal(new DateOnly(2025, 4, 20), bounds.EndInclusive);
        Assert.Equal(31, bounds.EndInclusive.DayNumber - bounds.StartInclusive.DayNumber + 1);
    }

    [Fact]
    public void Esfand_1403_ends_day_before_norooz_1404()
    {
        var esfand = JalaliBudgetPeriodBoundaries.ForJalaliMonth(1403, 12);
        var farvardin = JalaliBudgetPeriodBoundaries.ForJalaliMonth(1404, 1);
        Assert.Equal(esfand.EndInclusive.AddDays(1), farvardin.StartInclusive);
    }

    [Theory]
    [InlineData("2025-03-21", 1404, 1)]
    [InlineData("2025-04-20", 1404, 1)]
    [InlineData("2025-04-21", 1404, 2)]
    public void ResolveJalaliMonth_matches_calendar(string iso, int year, int month)
    {
        var date = DateOnly.Parse(iso);
        var resolved = JalaliBudgetPeriodBoundaries.ResolveJalaliMonth(date);
        Assert.Equal((year, month), resolved);
    }

    [Fact]
    public void Contains_boundary_days()
    {
        var bounds = JalaliBudgetPeriodBoundaries.ForJalaliMonth(1404, 6);
        Assert.True(JalaliBudgetPeriodBoundaries.Contains(bounds.StartInclusive, bounds));
        Assert.True(JalaliBudgetPeriodBoundaries.Contains(bounds.EndInclusive, bounds));
        Assert.False(JalaliBudgetPeriodBoundaries.Contains(bounds.StartInclusive.AddDays(-1), bounds));
        Assert.False(JalaliBudgetPeriodBoundaries.Contains(bounds.EndInclusive.AddDays(1), bounds));
    }
}