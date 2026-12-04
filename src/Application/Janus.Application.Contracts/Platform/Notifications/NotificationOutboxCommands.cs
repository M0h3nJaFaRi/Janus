using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations.Reminders;

namespace Janus.Application.Contracts.Platform.Notifications;

public sealed record DispatchNotificationOutboxCommand(DateTimeOffset AsOfUtc, int BatchSize, Guid IdempotencyId)
    : IIdempotentCommand<DispatchNotificationOutboxResultDto>, IAllowAnonymous;

public sealed record RequeueNotificationOutboxMessageCommand(Guid LedgerId, Guid MessageId, Guid IdempotencyId)
    : IIdempotentCommand<NotificationOutboxMessageDto>;

public sealed record ListNotificationOutboxMessagesQuery(Guid LedgerId, int Take = 50)
    : IQuery<IReadOnlyList<NotificationOutboxMessageDto>>;