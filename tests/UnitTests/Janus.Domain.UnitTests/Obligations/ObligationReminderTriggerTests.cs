using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Domain.UnitTests.Obligations;

public sealed class ObligationReminderTriggerTests
{
    [Fact]
    public void MarkEnqueued_only_from_pending()
    {
        var trigger = ObligationReminderTrigger.CreatePending(
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            Guid.CreateVersion7(),
            new DateOnly(2026, 3, 1),
            1,
            NotificationChannel.Push,
            DateTimeOffset.UtcNow);

        trigger.MarkEnqueued(Guid.CreateVersion7());
        Assert.Equal(ObligationReminderTriggerStatus.Enqueued, trigger.Status);
        Assert.Throws<InvalidOperationException>(() => trigger.MarkEnqueued(Guid.CreateVersion7()));
    }
}