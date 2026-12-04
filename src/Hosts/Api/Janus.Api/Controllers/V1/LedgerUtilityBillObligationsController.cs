using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateUtilityBill;
using Janus.Application.Contracts.Obligations.UtilityBills;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/utility-bills")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerUtilityBillObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateUtilityBillRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateUtilityBillCommand(
                ledgerId,
                body.Title,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.ProviderName,
                body.BillId,
                body.PaymentId,
                body.DueOn,
                body.Amount,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListUtilityBillsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{obligationId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetUtilityBillQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/mark-due")]
    public async Task<IActionResult> MarkDueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new MarkUtilityBillDueCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/mark-overdue")]
    public async Task<IActionResult> MarkOverdueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new MarkUtilityBillOverdueCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/cancel")]
    public async Task<IActionResult> CancelAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new CancelUtilityBillCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/pay")]
    public async Task<IActionResult> PayAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] PayObligationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new PayUtilityBillCommand(ledgerId, obligationId, body.PaidOn, body.LiquidAccountId, body.Memo, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}