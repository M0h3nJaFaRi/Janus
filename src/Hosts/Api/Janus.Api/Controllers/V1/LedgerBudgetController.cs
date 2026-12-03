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
using Janus.Application.Contracts.Budgeting.Goals;
using Janus.Application.Contracts.Budgeting.GoalTemplates;
using Janus.Application.Contracts.Budgeting.RoundUp;
using Janus.Application.Contracts.Budgeting.EmergencyFund;
using Janus.Application.Contracts.Budgeting.GoalAllocation;
using Janus.Application.Contracts.Budgeting.CopyPeriod;
using Janus.Application.Contracts.Budgeting.MonthLock;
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

    [HttpGet("goals")]
    public async Task<IActionResult> ListGoalsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListBudgetSavingsGoalsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("goals")]
    public async Task<IActionResult> CreateGoalAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateGoalRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBudgetSavingsGoalCommand(
                ledgerId, body.Kind, body.Name, body.TargetAmount, body.SavedAmount, body.TargetDate,
                body.Priority, body.SortOrder, body.MonthlyContributionCap, body.GoalTemplateId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPatch("goals/{goalId:guid}")]
    public async Task<IActionResult> UpdateGoalAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid goalId,
        [FromBody] UpdateGoalRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateBudgetSavingsGoalCommand(
                ledgerId, goalId, body.Name, body.TargetAmount, body.TargetDate, body.Priority, body.SortOrder,
                body.MonthlyContributionCap, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("goals/{goalId:guid}")]
    public async Task<IActionResult> DeleteGoalAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid goalId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        await commands.SendAsync(new DeleteBudgetSavingsGoalCommand(ledgerId, goalId, idempotencyId), cancellationToken)
            .ConfigureAwait(false);
        return NoContentResponse();
    }

    [HttpPatch("goals/{goalId:guid}/saved-amount")]
    public async Task<IActionResult> AdjustGoalSavedAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid goalId,
        [FromBody] AdjustGoalSavedRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new AdjustBudgetSavingsGoalSavedCommand(ledgerId, goalId, body.SavedAmount, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("goal-templates")]
    public async Task<IActionResult> ListGoalTemplatesAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListBudgetGoalTemplatesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("goal-templates")]
    public async Task<IActionResult> CreateGoalTemplateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateGoalTemplateRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBudgetGoalTemplateCommand(
                ledgerId, body.Name, body.Kind, body.DefaultTargetAmount, body.DefaultPriority, body.SortOrder, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPost("goal-templates/{templateId:guid}/instantiate")]
    public async Task<IActionResult> InstantiateGoalTemplateAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid templateId,
        [FromBody] InstantiateGoalTemplateRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBudgetSavingsGoalFromTemplateCommand(
                ledgerId, templateId, body.NameOverride, body.TargetAmountOverride, body.TargetDate, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet("round-up")]
    public async Task<IActionResult> GetRoundUpRuleAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBudgetRoundUpRuleQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("round-up")]
    public async Task<IActionResult> UpdateRoundUpRuleAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] UpdateRoundUpRuleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateBudgetRoundUpRuleCommand(ledgerId, body.IsEnabled, body.RoundUpIncrement, body.DestinationGoalId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("emergency-fund")]
    public async Task<IActionResult> GetEmergencyFundAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetEmergencyFundStatusQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("emergency-fund")]
    public async Task<IActionResult> ConfigureEmergencyFundAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] ConfigureEmergencyFundRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ConfigureEmergencyFundCommand(ledgerId, body.MonthlyBaseline, body.TargetMonths, body.CreateGoalIfMissing, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("goals/allocation/simulate")]
    public async Task<IActionResult> SimulateGoalAllocationAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] decimal poolAmount,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new SimulateGoalPoolAllocationQuery(ledgerId, poolAmount), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("periods/{periodId:guid}/goals/allocate-pool")]
    public async Task<IActionResult> ApplyGoalPoolAllocationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        [FromBody] ApplyGoalPoolRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ApplyGoalPoolAllocationCommand(ledgerId, periodId, body.PoolAmount, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("periods/{targetPeriodId:guid}/copy-from/{sourcePeriodId:guid}")]
    public async Task<IActionResult> CopyPeriodWithRolloverAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid targetPeriodId,
        [FromRoute] Guid sourcePeriodId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CopyBudgetPeriodWithRolloverCommand(ledgerId, targetPeriodId, sourcePeriodId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("periods/{periodId:guid}/lock")]
    public async Task<IActionResult> GetMonthLockAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBudgetMonthLockQuery(ledgerId, periodId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("periods/{periodId:guid}/lock")]
    public async Task<IActionResult> LockMonthAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new LockBudgetMonthCommand(ledgerId, periodId, idempotencyId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("periods/{periodId:guid}/unlock")]
    public async Task<IActionResult> UnlockMonthAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        [FromBody] UnlockBudgetMonthRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UnlockBudgetMonthCommand(ledgerId, periodId, body.Reason, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("periods/{periodId:guid}/unlock-audits")]
    public async Task<IActionResult> ListUnlockAuditsAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid periodId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListBudgetMonthUnlockAuditsQuery(ledgerId, periodId), cancellationToken)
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

    public sealed record CreateGoalRequest(
        BudgetSavingsGoalKindApi Kind,
        string Name,
        decimal TargetAmount,
        decimal SavedAmount,
        DateOnly? TargetDate,
        int Priority,
        int SortOrder,
        decimal? MonthlyContributionCap,
        Guid? GoalTemplateId);

    public sealed record UpdateGoalRequest(
        string Name,
        decimal TargetAmount,
        DateOnly? TargetDate,
        int Priority,
        int SortOrder,
        decimal? MonthlyContributionCap);

    public sealed record AdjustGoalSavedRequest(decimal SavedAmount);

    public sealed record CreateGoalTemplateRequest(
        string Name,
        BudgetSavingsGoalKindApi Kind,
        decimal DefaultTargetAmount,
        int DefaultPriority,
        int SortOrder);

    public sealed record InstantiateGoalTemplateRequest(
        string? NameOverride,
        decimal? TargetAmountOverride,
        DateOnly? TargetDate);

    public sealed record UpdateRoundUpRuleRequest(bool IsEnabled, decimal RoundUpIncrement, Guid? DestinationGoalId);

    public sealed record ConfigureEmergencyFundRequest(decimal MonthlyBaseline, int TargetMonths, bool CreateGoalIfMissing);

    public sealed record ApplyGoalPoolRequest(decimal PoolAmount);

    public sealed record UnlockBudgetMonthRequest(string Reason);
}