using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ledger.Search;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/transaction-search")]
public sealed class LedgerTransactionSearchController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost("query")]
    public async Task<IActionResult> SearchAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] SearchLedgerTransactionsRequest body,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new SearchLedgerTransactionsQuery(ledgerId, body.Spec, body.Skip, body.Take),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("saved-filters")]
    public async Task<IActionResult> ListSavedFiltersAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerSavedSearchFiltersQuery(ledgerId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("saved-filters")]
    public async Task<IActionResult> CreateSavedFilterAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateSavedFilterRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new CreateLedgerSavedSearchFilterCommand(
                ledgerId,
                body.Name,
                body.Spec,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("saved-filters/{filterId:guid}")]
    public async Task<IActionResult> UpdateSavedFilterAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid filterId,
        [FromBody] UpdateSavedFilterRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new UpdateLedgerSavedSearchFilterCommand(
                ledgerId,
                filterId,
                body.Name,
                body.Spec,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("saved-filters/{filterId:guid}")]
    public async Task<IActionResult> DeleteSavedFilterAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid filterId,
        CancellationToken cancellationToken)
    {
        await commands.SendAsync(
            new DeleteLedgerSavedSearchFilterCommand(ledgerId, filterId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    public sealed record SearchLedgerTransactionsRequest(LedgerTransactionSearchSpecDto Spec, int Skip = 0, int Take = 100);

    public sealed record CreateSavedFilterRequest(string Name, LedgerTransactionSearchSpecDto Spec);

    public sealed record UpdateSavedFilterRequest(string Name, LedgerTransactionSearchSpecDto Spec);
}