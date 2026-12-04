using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ReminderFireTimeCalculatorTests
{
    [Fact]
    public void ComputeFireAtUtc_uses_tehran_offset_for_winter_date()
    {
        var fireAt = ReminderFireTimeCalculator.ComputeFireAtUtc(
            new DateOnly(2026, 1, 15),
            daysBeforeDue: 1,
            new TimeOnly(9, 0));

        Assert.Equal(new DateTime(2026, 1, 14, 5, 30, 0, DateTimeKind.Utc), fireAt.UtcDateTime);
    }

    [Fact]
    public void BuildDedupKey_is_stable_for_same_inputs()
    {
        var obligationId = Guid.Parse("018f0000-0000-7000-8000-000000000001");
        var anchorId = Guid.Parse("018f0000-0000-7000-8000-000000000002");
        var dueOn = new DateOnly(2026, 6, 1);

        var a = ReminderFireTimeCalculator.BuildDedupKey(obligationId, anchorId, 3, dueOn, NotificationChannel.Push);
        var b = ReminderFireTimeCalculator.BuildDedupKey(obligationId, anchorId, 3, dueOn, NotificationChannel.Push);

        Assert.Equal(a, b);
        Assert.NotEqual(a, ReminderFireTimeCalculator.BuildDedupKey(obligationId, anchorId, 2, dueOn, NotificationChannel.Push));
    }
}