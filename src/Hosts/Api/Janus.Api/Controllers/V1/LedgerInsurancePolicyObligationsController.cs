using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations;
using Janus.Application.Contracts.Obligations.CreateInsurancePolicy;
using Janus.Application.Contracts.Obligations.InsurancePolicies;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/insurance-policies")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerInsurancePolicyObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateInsurancePolicyRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateInsurancePolicyCommand(
                ledgerId,
                body.Title,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.InsurerName,
                body.PolicyNumber,
                body.CoverageEndsOn,
                body.PremiumDueOn,
                body.PremiumAmount,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListInsurancePoliciesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{obligationId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetInsurancePolicyQuery(ledgerId, obligationId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/mark-premium-due")]
    public async Task<IActionResult> MarkPremiumDueAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new MarkInsurancePremiumDueCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/lapse")]
    public async Task<IActionResult> LapseAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] LapseInsurancePolicyRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new LapseInsurancePolicyCommand(ledgerId, obligationId, body.LapsedOn, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/expire")]
    public async Task<IActionResult> ExpireAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] ExpireInsurancePolicyRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ExpireInsurancePolicyCommand(ledgerId, obligationId, body.ExpiredOn, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/cancel")]
    public async Task<IActionResult> CancelAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new CancelInsurancePolicyCommand(ledgerId, obligationId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{obligationId:guid}/pay-premium")]
    public async Task<IActionResult> PayPremiumAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid obligationId,
        [FromBody] PayObligationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new PayInsurancePremiumCommand(ledgerId, obligationId, body.PaidOn, body.LiquidAccountId, body.Memo, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}