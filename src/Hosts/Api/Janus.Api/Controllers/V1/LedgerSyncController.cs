using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Platform.Sync;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/platform/sync")]
public sealed class LedgerSyncController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("cursor")]
    public async Task<IActionResult> GetCursorAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetSyncCursorQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("changes")]
    public async Task<IActionResult> GetChangesAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] ulong afterSeq = 0,
        [FromQuery] int limit = 100,
        CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(new GetSyncChangeFeedQuery(ledgerId, afterSeq, limit), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("push/transaction-memo")]
    public async Task<IActionResult> PushTransactionMemoAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] PushTransactionMemoRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new SyncPushLedgerTransactionMemoCommand(
                ledgerId,
                body.TransactionId,
                body.ExpectedRowVersion,
                body.Memo,
                body.ForceMergeMetadata,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);

        if (!result.Accepted)
            return Conflict(result);

        return OkResponse(result);
    }

    public sealed record PushTransactionMemoRequest(
        Guid TransactionId,
        uint ExpectedRowVersion,
        string? Memo,
        bool ForceMergeMetadata = false);
}