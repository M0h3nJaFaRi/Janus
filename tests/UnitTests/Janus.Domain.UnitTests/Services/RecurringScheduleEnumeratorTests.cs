using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules;
using Janus.Domain.Models.Core.Aggregate.LedgerRecurringRules.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class RecurringScheduleEnumeratorTests
{
    [Fact]
    public void Monthly_clamps_end_of_month_for_shorter_months()
    {
        var dates = RecurringScheduleEnumerator.Enumerate(
                LedgerRecurringFrequency.Monthly,
                interval: 1,
                scheduleStartOn: new DateOnly(2025, 1, 31),
                scheduleEndOn: new DateOnly(2025, 3, 31),
                dayOfWeek: null,
                dayOfMonth: 31,
                monthOfYear: null,
                inclusiveFrom: new DateOnly(2025, 1, 1),
                inclusiveThrough: new DateOnly(2025, 3, 31))
            .ToList();

        Assert.Equal(
            new[] { new DateOnly(2025, 1, 31), new DateOnly(2025, 2, 28), new DateOnly(2025, 3, 31) },
            dates);
    }

    [Fact]
    public void Daily_every_three_days_is_deterministic()
    {
        var dates = RecurringScheduleEnumerator.Enumerate(
                LedgerRecurringFrequency.Daily,
                interval: 3,
                scheduleStartOn: new DateOnly(2025, 6, 1),
                scheduleEndOn: null,
                dayOfWeek: null,
                dayOfMonth: null,
                monthOfYear: null,
                inclusiveFrom: new DateOnly(2025, 6, 5),
                inclusiveThrough: new DateOnly(2025, 6, 12))
            .ToList();

        Assert.Equal(
            new[] { new DateOnly(2025, 6, 7), new DateOnly(2025, 6, 10) },
            dates);
    }

    [Fact]
    public void Weekly_biweekly_on_monday()
    {
        var dates = RecurringScheduleEnumerator.Enumerate(
                LedgerRecurringFrequency.Weekly,
                interval: 2,
                scheduleStartOn: new DateOnly(2025, 6, 2),
                scheduleEndOn: new DateOnly(2025, 7, 1),
                dayOfWeek: DayOfWeek.Monday,
                dayOfMonth: null,
                monthOfYear: null,
                inclusiveFrom: new DateOnly(2025, 6, 1),
                inclusiveThrough: new DateOnly(2025, 7, 1))
            .ToList();

        Assert.Equal(
            new[]
            {
                new DateOnly(2025, 6, 2),
                new DateOnly(2025, 6, 16),
                new DateOnly(2025, 6, 30),
            },
            dates);
    }

    [Fact]
    public void Occurrence_id_is_stable_for_rule_and_date()
    {
        var ruleId = Guid.Parse("11111111-1111-4111-8111-111111111111");
        var date = new DateOnly(2025, 6, 15);

        var first = LedgerRecurringOccurrenceIds.Create(ruleId, date);
        var second = LedgerRecurringOccurrenceIds.Create(ruleId, date);

        Assert.Equal(first, second);
    }
}