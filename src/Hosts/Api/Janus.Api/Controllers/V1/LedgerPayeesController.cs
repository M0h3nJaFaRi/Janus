using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ledger.Payees;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/payees")]
public sealed class LedgerPayeesController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerPayeesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateLedgerPayeeRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new CreateLedgerPayeeCommand(ledgerId, body.DisplayName, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{payeeId:guid}/aliases")]
    public async Task<IActionResult> AddAliasAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid payeeId,
        [FromBody] AddLedgerPayeeAliasRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new AddLedgerPayeeAliasCommand(ledgerId, payeeId, body.AliasText, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("alias-suggestions")]
    public async Task<IActionResult> SuggestionsAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] int max = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(new ListPayeeAliasSuggestionsQuery(ledgerId, max), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("resolve-display")]
    public async Task<IActionResult> ResolveDisplayAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] string? memo,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ResolvePayeeDisplayQuery(ledgerId, memo), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateLedgerPayeeRequest(string DisplayName);

    public sealed record AddLedgerPayeeAliasRequest(string AliasText);
}