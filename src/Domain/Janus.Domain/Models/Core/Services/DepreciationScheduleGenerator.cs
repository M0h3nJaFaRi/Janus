using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Deterministic depreciation period generation (AST-05).</summary>
public static class DepreciationScheduleGenerator
{
    /// <summary>One generated period before persistence.</summary>
    public sealed record PeriodRow(
        int PeriodIndex,
        DateOnly PeriodEndOn,
        decimal OpeningBookValue,
        decimal DepreciationAmount,
        decimal ClosingBookValue);

    /// <summary>Builds life-month period rows ending on calendar month-ends from <paramref name="startOn"/>.</summary>
    public static IReadOnlyList<PeriodRow> Generate(
        DepreciationMethod method,
        decimal depreciableBasis,
        decimal salvageValue,
        int lifeMonths,
        decimal decliningBalanceMultiplier,
        DateOnly startOn)
    {
        if (lifeMonths < 1)
            throw new ArgumentOutOfRangeException(nameof(lifeMonths));

        if (depreciableBasis < salvageValue)
            throw new ArgumentOutOfRangeException(nameof(depreciableBasis));

        return method switch
        {
            DepreciationMethod.StraightLine => GenerateStraightLine(depreciableBasis, salvageValue, lifeMonths, startOn),
            DepreciationMethod.DecliningBalance => GenerateDecliningBalance(
                depreciableBasis, salvageValue, lifeMonths, decliningBalanceMultiplier, startOn),
            _ => throw new ArgumentOutOfRangeException(nameof(method)),
        };
    }

    /// <summary>Materializes period entities for a persisted schedule.</summary>
    public static IReadOnlyList<AssetDepreciationPeriod> ToEntities(
        Guid ledgerId,
        Guid scheduleId,
        IReadOnlyList<PeriodRow> rows,
        ulong? createdBy = null)
    {
        return rows.Select(r => AssetDepreciationPeriod.Create(
            Guid.CreateVersion7(),
            ledgerId,
            scheduleId,
            r.PeriodIndex,
            r.PeriodEndOn,
            r.OpeningBookValue,
            r.DepreciationAmount,
            r.ClosingBookValue,
            createdBy)).ToArray();
    }

    private static IReadOnlyList<PeriodRow> GenerateStraightLine(
        decimal depreciableBasis,
        decimal salvageValue,
        int lifeMonths,
        DateOnly startOn)
    {
        var depreciable = depreciableBasis - salvageValue;
        var baseCharge = decimal.Round(depreciable / lifeMonths, 8, MidpointRounding.ToEven);
        var rows = new List<PeriodRow>(lifeMonths);
        var book = depreciableBasis;
        var periodEnd = MonthEndContaining(startOn);

        for (var i = 1; i <= lifeMonths; i++)
        {
            if (i > 1)
                periodEnd = MonthEnd(periodEnd.AddMonths(1));

            var charge = i == lifeMonths
                ? book - salvageValue
                : baseCharge;

            var closing = book - charge;
            rows.Add(new PeriodRow(i, periodEnd, book, charge, closing));
            book = closing;
        }

        return rows;
    }

    private static IReadOnlyList<PeriodRow> GenerateDecliningBalance(
        decimal depreciableBasis,
        decimal salvageValue,
        int lifeMonths,
        decimal multiplier,
        DateOnly startOn)
    {
        if (multiplier <= 0m)
            throw new ArgumentOutOfRangeException(nameof(multiplier));

        var rate = multiplier / lifeMonths;
        var rows = new List<PeriodRow>(lifeMonths);
        var book = depreciableBasis;
        var periodEnd = MonthEndContaining(startOn);

        for (var i = 1; i <= lifeMonths; i++)
        {
            if (i > 1)
                periodEnd = MonthEnd(periodEnd.AddMonths(1));

            var uncapped = decimal.Round(book * rate, 8, MidpointRounding.ToEven);
            var maxCharge = book - salvageValue;
            var charge = Math.Min(uncapped, maxCharge);

            if (i == lifeMonths && book - charge > salvageValue)
                charge = book - salvageValue;

            var closing = book - charge;
            rows.Add(new PeriodRow(i, periodEnd, book, charge, closing));
            book = closing;
        }

        return rows;
    }

    private static DateOnly MonthEndContaining(DateOnly anchor) =>
        MonthEnd(anchor);

    private static DateOnly MonthEnd(DateOnly anyDayInMonth) =>
        new(anyDayInMonth.Year, anyDayInMonth.Month, DateTime.DaysInMonth(anyDayInMonth.Year, anyDayInMonth.Month));
}