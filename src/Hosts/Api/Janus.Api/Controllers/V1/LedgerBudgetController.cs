using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Budgeting;
using Janus.Application.Contracts.Budgeting.CreatePeriod;
using Janus.Application.Contracts.Budgeting.GetPeriod;
using Janus.Application.Contracts.Budgeting.GetSettings;
using Janus.Application.Contracts.Budgeting.ListPeriods;
using Janus.Application.Contracts.Budgeting.UpdateSettings;
using Janus.Application.Contracts.Budgeting.UpsertAllocation;
using Janus.Application.Contracts.Budgeting.CreateEnvelope;
using Janus.Application.Contracts.Budgeting.DeleteEnvelope;
using Janus.Application.Contracts.Budgeting.GetProgress;
using Janus.Application.Contracts.Budgeting.ListEnvelopes;
using Janus.Application.Contracts.Budgeting.UpdateEnvelope;
using Janus.Application.Contracts.Budgeting.UpsertEnvelopeFunding;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/budget")]
public sealed class LedgerBudgetController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("settings")]
    public async Task<IActionResult> GetSettingsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBudgetLedgerSettingsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("settings")]
    public async Task<IActionResult> UpdateSettingsAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] UpdateBudgetSettingsRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateBudgetLedgerSettingsCommand(ledgerId, body.CalendarKind, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("periods")]
    public async Task<IActionResult> ListPeriodsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListBudgetPeriodsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("periods")]
    public async Task<IActionResult> CreatePeriodAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateBudgetPeriodRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBudgetPeriodCommand(ledgerId, body.JalaliYear, body.JalaliMonth, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet("periods/{periodId:guid}")]
    public async Task<IActionResult> GetPeriodAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBudgetPeriodQuery(ledgerId, periodId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("envelopes")]
    public async Task<IActionResult> ListEnvelopesAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListBudgetEnvelopesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("envelopes")]
    public async Task<IActionResult> CreateEnvelopeAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateEnvelopeRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBudgetEnvelopeCommand(ledgerId, body.Name, body.CategoryId, body.SortOrder, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPatch("envelopes/{envelopeId:guid}")]
    public async Task<IActionResult> UpdateEnvelopeAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid envelopeId,
        [FromBody] UpdateEnvelopeRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateBudgetEnvelopeCommand(ledgerId, envelopeId, body.Name, body.CategoryId, body.SortOrder, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("envelopes/{envelopeId:guid}")]
    public async Task<IActionResult> DeleteEnvelopeAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid envelopeId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        await commands.SendAsync(new DeleteBudgetEnvelopeCommand(ledgerId, envelopeId, idempotencyId), cancellationToken)
            .ConfigureAwait(false);
        return NoContentResponse();
    }

    [HttpPut("periods/{periodId:guid}/envelopes/{envelopeId:guid}/funding")]
    public async Task<IActionResult> UpsertEnvelopeFundingAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        [FromRoute] Guid envelopeId,
        [FromBody] UpsertEnvelopeFundingRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpsertBudgetEnvelopeFundingCommand(ledgerId, periodId, envelopeId, body.AssignedAmount, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("periods/{periodId:guid}/progress")]
    public async Task<IActionResult> GetPeriodProgressAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBudgetPeriodProgressQuery(ledgerId, periodId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("periods/{periodId:guid}/categories/{categoryId:guid}")]
    public async Task<IActionResult> UpsertAllocationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        [FromRoute] Guid categoryId,
        [FromBody] UpsertBudgetAllocationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpsertBudgetCategoryAllocationCommand(
                ledgerId,
                periodId,
                categoryId,
                body.PlannedAmount,
                body.RolloverPolicy,
                body.RolloverCarryIn,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record UpdateBudgetSettingsRequest(BudgetPeriodCalendarKindApi CalendarKind);

    public sealed record CreateBudgetPeriodRequest(int JalaliYear, int JalaliMonth);

    public sealed record UpsertBudgetAllocationRequest(
        decimal PlannedAmount,
        BudgetRolloverPolicyApi RolloverPolicy,
        decimal RolloverCarryIn);

    public sealed record CreateEnvelopeRequest(string Name, Guid? CategoryId, int SortOrder);

    public sealed record UpdateEnvelopeRequest(string Name, Guid? CategoryId, int SortOrder);

    public sealed record UpsertEnvelopeFundingRequest(decimal AssignedAmount);
}