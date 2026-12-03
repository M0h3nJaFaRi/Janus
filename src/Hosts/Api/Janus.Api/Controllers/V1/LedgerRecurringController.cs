using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.LedgerRecurring;
using Janus.Api.Extensions;
using Janus.Application.Contracts.LedgerRecurring;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>Recurring transaction rules and occurrences (LED-10).</summary>
[ApiRoute("ledgers/{ledgerId:guid}/recurring")]
public sealed class LedgerRecurringController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("rules")]
    public async Task<IActionResult> ListRulesAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerRecurringRulesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("rules/{ruleId:guid}")]
    public async Task<IActionResult> GetRuleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetLedgerRecurringRuleQuery(ledgerId, ruleId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("rules")]
    public async Task<IActionResult> CreateRuleAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateLedgerRecurringRuleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateLedgerRecurringRuleCommand(
                ledgerId,
                body.Name,
                body.TransactionKind,
                body.Amount,
                body.PrimaryAccountId,
                body.CounterAccountId,
                body.Memo,
                body.CategoryId,
                body.ExchangeRate,
                body.ScheduleStartOn,
                body.ScheduleEndOn,
                body.Frequency,
                body.Interval,
                body.DayOfWeek,
                body.DayOfMonth,
                body.MonthOfYear,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPut("rules/{ruleId:guid}")]
    public async Task<IActionResult> UpdateRuleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid ruleId,
        [FromBody] UpdateLedgerRecurringRuleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateLedgerRecurringRuleCommand(
                ledgerId,
                ruleId,
                body.Name,
                body.Amount,
                body.Memo,
                body.CategoryId,
                body.ExchangeRate,
                body.ScheduleStartOn,
                body.ScheduleEndOn,
                body.Frequency,
                body.Interval,
                body.DayOfWeek,
                body.DayOfMonth,
                body.MonthOfYear,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("rules/{ruleId:guid}/pause")]
    public async Task<IActionResult> PauseRuleAsync([FromRoute] Guid ledgerId, [FromRoute] Guid ruleId, CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new PauseLedgerRecurringRuleCommand(ledgerId, ruleId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("rules/{ruleId:guid}/resume")]
    public async Task<IActionResult> ResumeRuleAsync([FromRoute] Guid ledgerId, [FromRoute] Guid ruleId, CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new ResumeLedgerRecurringRuleCommand(ledgerId, ruleId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("rules/{ruleId:guid}/end")]
    public async Task<IActionResult> EndRuleAsync([FromRoute] Guid ledgerId, [FromRoute] Guid ruleId, CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new EndLedgerRecurringRuleCommand(ledgerId, ruleId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("rules/{ruleId:guid}")]
    public async Task<IActionResult> DeleteRuleAsync([FromRoute] Guid ledgerId, [FromRoute] Guid ruleId, CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        await commands.SendAsync(new DeleteLedgerRecurringRuleCommand(ledgerId, ruleId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    [HttpGet("rules/{ruleId:guid}/occurrences")]
    public async Task<IActionResult> ListOccurrencesAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid ruleId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerRecurringOccurrencesQuery(ledgerId, ruleId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("occurrences/{occurrenceId:guid}/skip")]
    public async Task<IActionResult> SkipOccurrenceAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid occurrenceId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new SkipLedgerRecurringOccurrenceCommand(ledgerId, occurrenceId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("occurrences/{occurrenceId:guid}")]
    public async Task<IActionResult> EditOccurrenceAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid occurrenceId,
        [FromBody] EditLedgerRecurringOccurrenceRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new EditLedgerRecurringOccurrenceCommand(ledgerId, occurrenceId, body.AmountOverride, body.OccurredOnOverride, body.MemoOverride, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}