using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.CreateIssuedCheque;
using Janus.Application.Contracts.Obligations.IssuedCheques;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/issued-cheques")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerIssuedChequeObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateIssuedChequeRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateIssuedChequeCommand(
                ledgerId,
                body.Title,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.DueOn,
                body.Amount,
                body.SayadId,
                body.BankName,
                body.ChequeNumber,
                body.ChequeBookId,
                body.ChequeLeafId,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListIssuedChequesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{obligationId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetIssuedChequeQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/issue")]
    public async Task<IActionResult> IssueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new IssueIssuedChequeCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/present")]
    public async Task<IActionResult> PresentAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new PresentIssuedChequeCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/bounce")]
    public async Task<IActionResult> BounceAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new BounceIssuedChequeCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/cancel")]
    public async Task<IActionResult> CancelAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new CancelIssuedChequeCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/clear")]
    public async Task<IActionResult> ClearAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] ClearIssuedChequeRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ClearIssuedChequeCommand(
                ledgerId,
                obligationId,
                body.ClearedOn,
                body.LiquidAccountId,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}