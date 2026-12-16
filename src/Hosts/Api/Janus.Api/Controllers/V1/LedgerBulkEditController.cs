using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ledger.BulkEdit;
using Janus.Application.Contracts.Ledger.Search;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/bulk-edits")]
public sealed class LedgerBulkEditController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost("by-ids")]
    public async Task<IActionResult> ApplyByIdsAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] ApplyBulkEditByIdsRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new ApplyBulkEditByIdsCommand(ledgerId, body.TransactionIds, body.Patch, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("by-search")]
    public async Task<IActionResult> ApplyBySearchAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] ApplyBulkEditBySearchRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new ApplyBulkEditBySearchCommand(
                ledgerId,
                body.SearchSpec,
                body.Patch,
                body.MaxTransactions,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{sessionId:guid}/undo")]
    public async Task<IActionResult> UndoAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid sessionId,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new UndoLedgerBulkEditCommand(ledgerId, sessionId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{sessionId:guid}")]
    public async Task<IActionResult> GetSessionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid sessionId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetLedgerBulkEditSessionQuery(ledgerId, sessionId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record ApplyBulkEditByIdsRequest(IReadOnlyList<Guid> TransactionIds, BulkEditPatchDto Patch);

    public sealed record ApplyBulkEditBySearchRequest(
        LedgerTransactionSearchSpecDto SearchSpec,
        BulkEditPatchDto Patch,
        int MaxTransactions);
}