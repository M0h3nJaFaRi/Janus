using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Obligations.Reminders;
using Janus.Application.Contracts.Platform.Notifications;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.Obligations;
using Janus.Application.Platform.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Aggregate.PlatformNotifications.Repository;

namespace Janus.Application.Platform;

internal sealed class DispatchNotificationOutboxCommandHandler(
    INotificationOutboxRepository outbox,
    INotificationChannelSender sender,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DispatchNotificationOutboxCommand, DispatchNotificationOutboxResultDto>
{
    public async Task<DispatchNotificationOutboxResultDto> HandleAsync(
        DispatchNotificationOutboxCommand request,
        CancellationToken cancellationToken)
    {
        var batch = await outbox.ListDueForDispatchAsync(request.AsOfUtc, request.BatchSize, cancellationToken).ConfigureAwait(false);
        var sent = 0;
        var failed = 0;

        foreach (var message in batch)
        {
            message.MarkProcessing(clock.UtcNow);
            var error = await sender.SendAsync(message.Channel, message.TemplateCode, message.PayloadJson, message.DeliveryId, cancellationToken).ConfigureAwait(false);
            if (error is null)
            {
                message.MarkSent(clock.UtcNow);
                sent++;
            }
            else
            {
                var backoffSeconds = Math.Min(3600, 30 * (1 << Math.Min(message.AttemptCount, 6)));
                message.RecordFailure(error, clock.UtcNow.AddSeconds(backoffSeconds), clock.UtcNow);
                failed++;
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DispatchNotificationOutboxResultDto(batch.Count, sent, failed);
    }
}

internal sealed class ListNotificationOutboxMessagesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListNotificationOutboxMessagesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListNotificationOutboxMessagesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ListNotificationOutboxMessagesQueryHandler(INotificationOutboxRepository outbox)
    : IQueryHandler<ListNotificationOutboxMessagesQuery, IReadOnlyList<NotificationOutboxMessageDto>>
{
    public async Task<IReadOnlyList<NotificationOutboxMessageDto>> HandleAsync(
        ListNotificationOutboxMessagesQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await outbox.ListForLedgerAsync(request.LedgerId, request.Take, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToArray();
    }
}

internal sealed class RequeueNotificationOutboxMessageAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RequeueNotificationOutboxMessageCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RequeueNotificationOutboxMessageCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner);
}

internal sealed class RequeueNotificationOutboxMessageCommandHandler(
    INotificationOutboxRepository outbox,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RequeueNotificationOutboxMessageCommand, NotificationOutboxMessageDto>
{
    public async Task<NotificationOutboxMessageDto> HandleAsync(
        RequeueNotificationOutboxMessageCommand request,
        CancellationToken cancellationToken)
    {
        var message = await outbox.GetByIdForUpdateAsync(request.LedgerId, request.MessageId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("NotificationOutboxMessage", request.MessageId);

        message.RequeueForRetry(clock.UtcNow, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return message.ToDto();
    }
}