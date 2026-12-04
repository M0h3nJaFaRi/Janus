using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.CreatePromissoryNote;
using Janus.Application.Contracts.Obligations.PromissoryNotes;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/promissory-notes")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerPromissoryNoteObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreatePromissoryNoteRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreatePromissoryNoteCommand(
                ledgerId,
                body.Direction,
                body.Title,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.DueOn,
                body.Amount,
                body.CounterpartyName,
                body.SerialNumber,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListPromissoryNotesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{obligationId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetPromissoryNoteQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/issue")]
    public async Task<IActionResult> IssueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new IssuePayablePromissoryNoteCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/mark-due")]
    public async Task<IActionResult> MarkDueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new MarkPromissoryNoteDueCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/cancel")]
    public async Task<IActionResult> CancelAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new CancelPayablePromissoryNoteCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/return")]
    public async Task<IActionResult> ReturnAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new ReturnReceivablePromissoryNoteCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/default")]
    public async Task<IActionResult> DefaultAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new DefaultPromissoryNoteCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/settle")]
    public async Task<IActionResult> SettleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] SettlePromissoryNoteRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new SettlePromissoryNoteCommand(
                ledgerId,
                obligationId,
                body.SettledOn,
                body.LiquidAccountId,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}