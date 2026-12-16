using Janus.Application.Contracts.Platform.Webhooks.Enums;

namespace Janus.Application.Contracts.Platform.Webhooks;

public sealed record WebhookSubscriptionDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    string TargetUrl,
    bool IsEnabled,
    string? EventFilter);

public sealed record WebhookOutboxMessageDto(
    Guid Id,
    Guid LedgerId,
    Guid WebhookSubscriptionId,
    Guid DeliveryId,
    string EventType,
    WebhookOutboxStatusApi Status,
    int AttemptCount,
    DateTimeOffset? NextAttemptAtUtc,
    string? LastError,
    DateTimeOffset CreatedAt);

public sealed record WebhookDeliveryLogEntryDto(
    Guid Id,
    Guid DeliveryId,
    int AttemptNumber,
    bool Succeeded,
    int? HttpStatusCode,
    string? ErrorMessage,
    DateTimeOffset CreatedAt);

public sealed record DispatchWebhookOutboxResultDto(int Attempted, int Sent, int Failed);