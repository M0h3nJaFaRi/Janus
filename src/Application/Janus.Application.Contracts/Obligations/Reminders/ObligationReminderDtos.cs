using Janus.Application.Contracts.Platform.Notifications.Enums;

namespace Janus.Application.Contracts.Obligations.Reminders;

public sealed record ObligationReminderStageDto(
    int DaysBeforeDue,
    NotificationChannelApi Channel,
    TimeOnly? LocalFireTime);

public sealed record ObligationReminderScheduleDto(
    Guid ScheduleId,
    Guid ObligationId,
    bool IsEnabled,
    IReadOnlyList<ObligationReminderStageDto> Stages);

public sealed record ProcessDueReminderTriggersResultDto(int TriggersProcessed, int OutboxEnqueued);

public sealed record RefreshObligationReminderTriggersResultDto(int TriggersCreated, int TriggersSuperseded);

public sealed record DispatchNotificationOutboxResultDto(int Attempted, int Sent, int Failed);

public sealed record NotificationOutboxMessageDto(
    Guid MessageId,
    Guid DeliveryId,
    NotificationChannelApi Channel,
    string TemplateCode,
    NotificationOutboxStatusApi Status,
    int AttemptCount,
    DateTimeOffset? NextAttemptAtUtc,
    string? LastError,
    DateTimeOffset CreatedAtUtc);