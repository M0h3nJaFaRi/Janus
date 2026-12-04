using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Platform.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/platform/notification-outbox")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerNotificationOutboxController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, [FromQuery] int take = 50, CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(new ListNotificationOutboxMessagesQuery(ledgerId, take), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{messageId:guid}/requeue")]
    public async Task<IActionResult> RequeueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid messageId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new RequeueNotificationOutboxMessageCommand(ledgerId, messageId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}