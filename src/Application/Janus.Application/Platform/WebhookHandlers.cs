using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Framework.Time;
using Janus.Application.Contracts.Platform.Webhooks;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Application.Platform.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Collaboration;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Entities;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Enums;
using Janus.Domain.Models.Core.Aggregate.PlatformWebhooks.Repository;

namespace Janus.Application.Platform;

internal sealed class CreateWebhookSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateWebhookSubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageWebhookSubscriptions, cancellationToken);
}

internal sealed class CreateWebhookSubscriptionCommandHandler(
    IWebhookSubscriptionRepository subscriptions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateWebhookSubscriptionCommand, WebhookSubscriptionDto>
{
    public async Task<WebhookSubscriptionDto> HandleAsync(CreateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var row = WebhookSubscription.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.TargetUrl,
            request.SigningSecret,
            request.IsEnabled,
            request.EventFilter);

        await subscriptions.AddAsync(row, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class UpdateWebhookSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<UpdateWebhookSubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(UpdateWebhookSubscriptionCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageWebhookSubscriptions, cancellationToken);
}

internal sealed class UpdateWebhookSubscriptionCommandHandler(
    IWebhookSubscriptionRepository subscriptions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<UpdateWebhookSubscriptionCommand, WebhookSubscriptionDto>
{
    public async Task<WebhookSubscriptionDto> HandleAsync(UpdateWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var row = await subscriptions.GetByIdForUpdateAsync(request.LedgerId, request.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("WebhookSubscription", request.SubscriptionId);

        row.Update(request.Name, request.TargetUrl, request.IsEnabled, request.EventFilter, request.SigningSecret);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return row.ToDto();
    }
}

internal sealed class DeleteWebhookSubscriptionAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DeleteWebhookSubscriptionCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DeleteWebhookSubscriptionCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageWebhookSubscriptions, cancellationToken);
}

internal sealed class DeleteWebhookSubscriptionCommandHandler(
    IWebhookSubscriptionRepository subscriptions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DeleteWebhookSubscriptionCommand, Unit>
{
    public async Task<Unit> HandleAsync(DeleteWebhookSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var row = await subscriptions.GetByIdForUpdateAsync(request.LedgerId, request.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("WebhookSubscription", request.SubscriptionId);

        row.Delete();
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return default;
    }
}

internal sealed class ListWebhookSubscriptionsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListWebhookSubscriptionsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListWebhookSubscriptionsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewWebhookDiagnostics, cancellationToken);
}

internal sealed class ListWebhookSubscriptionsQueryHandler(IWebhookSubscriptionRepository subscriptions)
    : IQueryHandler<ListWebhookSubscriptionsQuery, IReadOnlyList<WebhookSubscriptionDto>>
{
    public async Task<IReadOnlyList<WebhookSubscriptionDto>> HandleAsync(ListWebhookSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var rows = await subscriptions.ListAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class EnqueueWebhookOutboxMessageAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<EnqueueWebhookOutboxMessageCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(EnqueueWebhookOutboxMessageCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ManageWebhookSubscriptions, cancellationToken);
}

internal sealed class EnqueueWebhookOutboxMessageCommandHandler(
    IWebhookSubscriptionRepository subscriptions,
    IWebhookOutboxRepository outbox,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<EnqueueWebhookOutboxMessageCommand, WebhookOutboxMessageDto>
{
    public async Task<WebhookOutboxMessageDto> HandleAsync(EnqueueWebhookOutboxMessageCommand request, CancellationToken cancellationToken)
    {
        var deliveryId = request.DeliveryId ?? Guid.CreateVersion7();
        var existing = await outbox.GetByDeliveryIdAsync(deliveryId, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return existing.ToDto();

        var subscription = await subscriptions.GetByIdAsync(request.LedgerId, request.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("WebhookSubscription", request.SubscriptionId);

        if (!subscription.IsEnabled)
            throw new InvalidOperationException("Webhook subscription is disabled.");

        if (!subscription.AcceptsEventType(request.EventType))
            throw new InvalidOperationException("Event type is not accepted by subscription filter.");

        var message = WebhookOutboxMessage.Enqueue(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.SubscriptionId,
            request.EventType,
            request.PayloadJson,
            deliveryId);

        await outbox.AddAsync(message, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return message.ToDto();
    }
}

internal sealed class ListWebhookOutboxMessagesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListWebhookOutboxMessagesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListWebhookOutboxMessagesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewWebhookDiagnostics, cancellationToken);
}

internal sealed class ListWebhookOutboxMessagesQueryHandler(IWebhookOutboxRepository outbox)
    : IQueryHandler<ListWebhookOutboxMessagesQuery, IReadOnlyList<WebhookOutboxMessageDto>>
{
    public async Task<IReadOnlyList<WebhookOutboxMessageDto>> HandleAsync(ListWebhookOutboxMessagesQuery request, CancellationToken cancellationToken)
    {
        var rows = await outbox.ListForLedgerAsync(request.LedgerId, request.Take, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class ListWebhookDeliveryLogAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListWebhookDeliveryLogQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListWebhookDeliveryLogQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequirePermissionAsync(
            currentUser, members, request.LedgerId, LedgerPermission.ViewWebhookDiagnostics, cancellationToken);
}

internal sealed class ListWebhookDeliveryLogQueryHandler(IWebhookDeliveryLogRepository logs)
    : IQueryHandler<ListWebhookDeliveryLogQuery, IReadOnlyList<WebhookDeliveryLogEntryDto>>
{
    public async Task<IReadOnlyList<WebhookDeliveryLogEntryDto>> HandleAsync(ListWebhookDeliveryLogQuery request, CancellationToken cancellationToken)
    {
        var rows = await logs.ListForMessageAsync(request.LedgerId, request.OutboxMessageId, cancellationToken).ConfigureAwait(false);
        return rows.Select(r => r.ToDto()).ToList();
    }
}

internal sealed class DispatchWebhookOutboxCommandHandler(
    IWebhookOutboxRepository outbox,
    IWebhookSubscriptionRepository subscriptions,
    IWebhookDeliveryLogRepository deliveryLog,
    IWebhookHttpSender sender,
    ISystemClock clock,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DispatchWebhookOutboxCommand, DispatchWebhookOutboxResultDto>
{
    public async Task<DispatchWebhookOutboxResultDto> HandleAsync(DispatchWebhookOutboxCommand request, CancellationToken cancellationToken)
    {
        var batch = await outbox.ListDueForDispatchAsync(request.AsOfUtc, request.BatchSize, cancellationToken).ConfigureAwait(false);
        var sent = 0;
        var failed = 0;

        foreach (var message in batch)
        {
            var subscription = await subscriptions.GetByIdAsync(message.LedgerId, message.WebhookSubscriptionId, cancellationToken)
                .ConfigureAwait(false);
            if (subscription is null || !subscription.IsEnabled)
            {
                message.RecordFailure("subscription unavailable", clock.UtcNow.AddHours(1), clock.UtcNow);
                failed++;
                continue;
            }

            message.MarkProcessing(clock.UtcNow);
            var attemptNumber = message.AttemptCount + 1;

            if (!Uri.TryCreate(subscription.TargetUrl, UriKind.Absolute, out var target))
            {
                message.RecordFailure("invalid target url", clock.UtcNow.AddHours(1), clock.UtcNow);
                await deliveryLog.AddAsync(
                    WebhookDeliveryLogEntry.Record(
                        Guid.CreateVersion7(),
                        message.LedgerId,
                        message.Id,
                        message.DeliveryId,
                        attemptNumber,
                        succeeded: false,
                        null,
                        "invalid target url"),
                    cancellationToken).ConfigureAwait(false);
                failed++;
                continue;
            }

            var result = await sender.SendAsync(
                target,
                subscription.SigningSecret,
                message.EventType,
                message.PayloadJson,
                message.DeliveryId,
                cancellationToken).ConfigureAwait(false);

            await deliveryLog.AddAsync(
                WebhookDeliveryLogEntry.Record(
                    Guid.CreateVersion7(),
                    message.LedgerId,
                    message.Id,
                    message.DeliveryId,
                    attemptNumber,
                    result.Succeeded,
                    result.HttpStatusCode,
                    result.ErrorMessage),
                cancellationToken).ConfigureAwait(false);

            if (result.Succeeded)
            {
                message.MarkSent(clock.UtcNow);
                sent++;
            }
            else
            {
                var backoffSeconds = Math.Min(3600, 30 * (1 << Math.Min(attemptNumber - 1, 6)));
                message.RecordFailure(result.ErrorMessage ?? "delivery failed", clock.UtcNow.AddSeconds(backoffSeconds), clock.UtcNow);
                failed++;
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new DispatchWebhookOutboxResultDto(batch.Count, sent, failed);
    }
}