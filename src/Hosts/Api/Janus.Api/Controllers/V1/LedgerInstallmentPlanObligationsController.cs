using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.CreateInstallmentPlan;
using Janus.Application.Contracts.Obligations.GetInstallmentPlan;
using Janus.Application.Contracts.Obligations.ListInstallmentPlans;
using Janus.Application.Contracts.Obligations.MarkInstallmentDue;
using Janus.Application.Contracts.Obligations.MarkInstallmentOverdue;
using Janus.Application.Contracts.Obligations.PayInstallment;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/installment-plans")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerInstallmentPlanObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateInstallmentPlanRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateInstallmentPlanCommand(
                ledgerId,
                body.Direction,
                body.Title,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.Schedule,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListInstallmentPlansQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{obligationId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetInstallmentPlanQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/installments/{installmentId:guid}/mark-due")]
    public async Task<IActionResult> MarkDueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromRoute] Guid installmentId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new MarkInstallmentDueCommand(ledgerId, obligationId, installmentId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/installments/{installmentId:guid}/mark-overdue")]
    public async Task<IActionResult> MarkOverdueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromRoute] Guid installmentId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new MarkInstallmentOverdueCommand(ledgerId, obligationId, installmentId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/installments/{installmentId:guid}/pay")]
    public async Task<IActionResult> PayAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromRoute] Guid installmentId,
        [FromBody] PayInstallmentRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new PayInstallmentCommand(
                ledgerId,
                obligationId,
                installmentId,
                body.PaidOn,
                body.LiquidAccountId,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}