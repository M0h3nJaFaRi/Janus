using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Platform.Webhooks;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/platform/webhooks")]
public sealed class LedgerWebhooksController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("subscriptions")]
    public async Task<IActionResult> ListSubscriptionsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListWebhookSubscriptionsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("subscriptions")]
    public async Task<IActionResult> CreateSubscriptionAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateWebhookSubscriptionRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new CreateWebhookSubscriptionCommand(
                ledgerId,
                body.Name,
                body.TargetUrl,
                body.SigningSecret,
                body.IsEnabled,
                body.EventFilter,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("subscriptions/{subscriptionId:guid}")]
    public async Task<IActionResult> UpdateSubscriptionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid subscriptionId,
        [FromBody] UpdateWebhookSubscriptionRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new UpdateWebhookSubscriptionCommand(
                ledgerId,
                subscriptionId,
                body.Name,
                body.TargetUrl,
                body.IsEnabled,
                body.EventFilter,
                body.SigningSecret,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("subscriptions/{subscriptionId:guid}")]
    public async Task<IActionResult> DeleteSubscriptionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid subscriptionId,
        CancellationToken cancellationToken)
    {
        await commands.SendAsync(
            new DeleteWebhookSubscriptionCommand(ledgerId, subscriptionId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    [HttpGet("outbox")]
    public async Task<IActionResult> ListOutboxAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] int take = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(new ListWebhookOutboxMessagesQuery(ledgerId, take), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("subscriptions/{subscriptionId:guid}/enqueue")]
    public async Task<IActionResult> EnqueueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid subscriptionId,
        [FromBody] EnqueueWebhookRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new EnqueueWebhookOutboxMessageCommand(
                ledgerId,
                subscriptionId,
                body.EventType,
                body.PayloadJson,
                body.DeliveryId,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("outbox/{messageId:guid}/deliveries")]
    public async Task<IActionResult> ListDeliveriesAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid messageId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListWebhookDeliveryLogQuery(ledgerId, messageId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateWebhookSubscriptionRequest(
        string Name,
        string TargetUrl,
        string SigningSecret,
        bool IsEnabled = true,
        string? EventFilter = null);

    public sealed record UpdateWebhookSubscriptionRequest(
        string Name,
        string TargetUrl,
        bool IsEnabled,
        string? EventFilter,
        string? SigningSecret);

    public sealed record EnqueueWebhookRequest(string EventType, string PayloadJson, Guid? DeliveryId = null);
}