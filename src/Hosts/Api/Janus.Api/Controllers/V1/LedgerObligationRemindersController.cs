using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Obligations.Reminders;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/{obligationId:guid}/reminders")]
public sealed class LedgerObligationRemindersController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPut]
    public async Task<IActionResult> PutScheduleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] PutObligationReminderScheduleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new PutObligationReminderScheduleCommand(ledgerId, obligationId, body.IsEnabled, body.Stages, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetScheduleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetObligationReminderScheduleQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("refresh-triggers")]
    public async Task<IActionResult> RefreshTriggersAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RefreshObligationReminderTriggersCommand(ledgerId, obligationId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}

public sealed record PutObligationReminderScheduleRequest(bool IsEnabled, IReadOnlyList<ObligationReminderStageDto> Stages);