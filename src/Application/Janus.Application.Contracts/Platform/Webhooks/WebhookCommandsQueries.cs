using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Common.Application.Authorization.Abstraction;

namespace Janus.Application.Contracts.Platform.Webhooks;

public sealed record CreateWebhookSubscriptionCommand(
    Guid LedgerId,
    string Name,
    string TargetUrl,
    string SigningSecret,
    bool IsEnabled,
    string? EventFilter,
    Guid IdempotencyId) : ICommand<WebhookSubscriptionDto>;

public sealed record UpdateWebhookSubscriptionCommand(
    Guid LedgerId,
    Guid SubscriptionId,
    string Name,
    string TargetUrl,
    bool IsEnabled,
    string? EventFilter,
    string? SigningSecret,
    Guid IdempotencyId) : ICommand<WebhookSubscriptionDto>;

public sealed record DeleteWebhookSubscriptionCommand(
    Guid LedgerId,
    Guid SubscriptionId,
    Guid IdempotencyId) : ICommand<Common.Application.Cqrs.Abstractions.Unit>;

public sealed record ListWebhookSubscriptionsQuery(Guid LedgerId) : IQuery<IReadOnlyList<WebhookSubscriptionDto>>;

public sealed record EnqueueWebhookOutboxMessageCommand(
    Guid LedgerId,
    Guid SubscriptionId,
    string EventType,
    string PayloadJson,
    Guid? DeliveryId,
    Guid IdempotencyId) : ICommand<WebhookOutboxMessageDto>;

public sealed record ListWebhookOutboxMessagesQuery(Guid LedgerId, int Take = 50)
    : IQuery<IReadOnlyList<WebhookOutboxMessageDto>>;

public sealed record ListWebhookDeliveryLogQuery(Guid LedgerId, Guid OutboxMessageId)
    : IQuery<IReadOnlyList<WebhookDeliveryLogEntryDto>>;

public sealed record DispatchWebhookOutboxCommand(DateTimeOffset AsOfUtc, int BatchSize, Guid IdempotencyId)
    : IIdempotentCommand<DispatchWebhookOutboxResultDto>, IAllowAnonymous;