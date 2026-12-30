using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Collaboration;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/collaboration/expense-shares")]
public sealed class LedgerExpenseSharesController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] bool includeSettled,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerExpenseSharesQuery(ledgerId, includeSettled), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("settle-up-plan")]
    public async Task<IActionResult> GetSettleUpPlanAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] string currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await queries
            .SendAsync(new GetExpenseShareSettleUpPlanQuery(ledgerId, currencyCode), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("settlements")]
    public async Task<IActionResult> ListSettlementsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerExpenseSettlementsQuery(ledgerId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{expenseShareId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid expenseShareId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetLedgerExpenseShareQuery(ledgerId, expenseShareId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateExpenseShareRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new CreateLedgerExpenseShareCommand(
                ledgerId,
                body.Title,
                body.TotalAmount,
                body.CurrencyCode,
                body.PaidByCounterpartyId,
                body.ExpenseOn,
                body.Participants,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPost("{expenseShareId:guid}/settle")]
    public async Task<IActionResult> MarkSettledAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid expenseShareId,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new MarkLedgerExpenseShareSettledCommand(ledgerId, expenseShareId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("settlements")]
    public async Task<IActionResult> RecordSettlementAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RecordSettlementRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new RecordLedgerExpenseSettlementCommand(
                ledgerId,
                body.FromCounterpartyId,
                body.ToCounterpartyId,
                body.Amount,
                body.CurrencyCode,
                body.SettledOn,
                body.Memo,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    public sealed record CreateExpenseShareRequest(
        string Title,
        decimal TotalAmount,
        string CurrencyCode,
        Guid PaidByCounterpartyId,
        DateOnly ExpenseOn,
        IReadOnlyList<ExpenseShareParticipantInputDto> Participants);

    public sealed record RecordSettlementRequest(
        Guid FromCounterpartyId,
        Guid ToCounterpartyId,
        decimal Amount,
        string CurrencyCode,
        DateOnly SettledOn,
        string? Memo);
}