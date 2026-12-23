using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Collaboration.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/collaboration/counterparties")]
public sealed class LedgerCounterpartiesController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerCounterpartiesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateCounterpartyRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new CreateLedgerCounterpartyCommand(ledgerId, body.DisplayName, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{counterpartyId:guid}/loan-entries")]
    public async Task<IActionResult> ListLoanEntriesAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid counterpartyId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListCounterpartyLoanEntriesQuery(ledgerId, counterpartyId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{counterpartyId:guid}/loan-entries")]
    public async Task<IActionResult> PostLoanEntryAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid counterpartyId,
        [FromBody] PostLoanEntryRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new PostCounterpartyLoanEntryCommand(
                ledgerId,
                counterpartyId,
                body.Kind,
                body.Amount,
                body.CurrencyCode,
                body.OccurredOn,
                body.Memo,
                body.LedgerTransactionId,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{counterpartyId:guid}/balance")]
    public async Task<IActionResult> GetBalanceAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid counterpartyId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetCounterpartyBalanceQuery(ledgerId, counterpartyId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateCounterpartyRequest(string DisplayName);

    public sealed record PostLoanEntryRequest(
        CounterpartyLoanEntryKindApi Kind,
        decimal Amount,
        string CurrencyCode,
        DateOnly OccurredOn,
        string? Memo,
        Guid? LedgerTransactionId);
}