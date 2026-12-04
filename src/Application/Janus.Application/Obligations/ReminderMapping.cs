using Janus.Application.Contracts.Obligations.Reminders;
using Janus.Application.Contracts.Platform.Notifications.Enums;
using Janus.Domain.Models.Core.Aggregate.ObligationReminders;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Enums;

namespace Janus.Application.Obligations;

internal static class ReminderMapping
{
    public static ObligationReminderScheduleDto ToDto(this ObligationReminderSchedule schedule) =>
        new(
            schedule.Id,
            schedule.ObligationId,
            schedule.IsEnabled,
            schedule.Stages
                .OrderByDescending(s => s.DaysBeforeDue)
                .Select(s => new ObligationReminderStageDto(s.DaysBeforeDue, s.Channel.ToApi(), s.LocalFireTime))
                .ToArray());

    public static NotificationOutboxMessageDto ToDto(this NotificationOutboxMessage message) =>
        new(
            message.Id,
            message.DeliveryId,
            message.Channel.ToApi(),
            message.TemplateCode,
            message.Status.ToApi(),
            message.AttemptCount,
            message.NextAttemptAtUtc,
            message.LastError,
            message.CreatedAt);

    public static NotificationChannel ToDomain(this NotificationChannelApi channel) =>
        channel switch
        {
            NotificationChannelApi.Push => NotificationChannel.Push,
            NotificationChannelApi.Sms => NotificationChannel.Sms,
            _ => throw new ArgumentOutOfRangeException(nameof(channel)),
        };

    private static NotificationChannelApi ToApi(this NotificationChannel channel) =>
        channel switch
        {
            NotificationChannel.Push => NotificationChannelApi.Push,
            NotificationChannel.Sms => NotificationChannelApi.Sms,
            _ => throw new ArgumentOutOfRangeException(nameof(channel)),
        };

    private static NotificationOutboxStatusApi ToApi(this NotificationOutboxStatus status) =>
        status switch
        {
            NotificationOutboxStatus.Pending => NotificationOutboxStatusApi.Pending,
            NotificationOutboxStatus.Processing => NotificationOutboxStatusApi.Processing,
            NotificationOutboxStatus.Sent => NotificationOutboxStatusApi.Sent,
            NotificationOutboxStatus.Failed => NotificationOutboxStatusApi.Failed,
            NotificationOutboxStatus.DeadLetter => NotificationOutboxStatusApi.DeadLetter,
            _ => throw new ArgumentOutOfRangeException(nameof(status)),
        };
}