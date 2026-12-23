using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Collaboration;
using Janus.Application.Contracts.Ledgers;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>
/// Shared ledger invitations and permission catalog (M6 B2).
/// </summary>
[ApiRoute("ledgers")]
public sealed class LedgerCollaborationController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("{ledgerId:guid}/collaboration/my-permissions")]
    public async Task<IActionResult> GetMyPermissionsAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetMyLedgerPermissionsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{ledgerId:guid}/collaboration/invitations")]
    public async Task<IActionResult> ListInvitationsAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerInvitationsQuery(ledgerId, status), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{ledgerId:guid}/collaboration/invitations")]
    public async Task<IActionResult> CreateInvitationAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateLedgerInvitationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateLedgerInvitationCommand(ledgerId, body.InviteeEmail, body.Role, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpDelete("{ledgerId:guid}/collaboration/invitations/{invitationId:guid}")]
    public async Task<IActionResult> RevokeInvitationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid invitationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        await commands.SendAsync(new RevokeLedgerInvitationCommand(ledgerId, invitationId, idempotencyId), cancellationToken)
            .ConfigureAwait(false);
        return NoContentResponse();
    }
}

[ApiRoute("me")]
public sealed class MeCollaborationController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("ledger-invitations")]
    public async Task<IActionResult> ListMyInvitationsAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListMyPendingInvitationsQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("ledger-invitations/{invitationId:guid}/accept")]
    public async Task<IActionResult> AcceptInvitationAsync(
        [FromRoute] Guid invitationId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(new AcceptLedgerInvitationCommand(invitationId, idempotencyId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }
}

public sealed record CreateLedgerInvitationRequest(string InviteeEmail, LedgerMemberRoleApi Role);