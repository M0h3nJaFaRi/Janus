using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.Ledgers;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ledgers.AddLedgerMember;
using Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole;
using Janus.Application.Contracts.Ledgers.CreateLedger;
using Janus.Application.Contracts.Ledgers.GetLedger;
using Janus.Application.Contracts.Ledgers.ListLedgerMembers;
using Janus.Application.Contracts.Ledgers.ListLedgers;
using Janus.Application.Contracts.Ledgers.RemoveLedgerMember;
using Janus.Application.Contracts.Ledgers.UpdateLedger;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>
/// Workspace ledger and membership APIs (M0).
/// </summary>
[ApiRoute("ledgers")]
public sealed class LedgersController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgersQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromBody] CreateLedgerRequest body, CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateLedgerCommand(body.Name, body.BaseCurrencyCode, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedAtAction(nameof(GetAsync), new { ledgerId = result.Id, version = "1.0" }, result);
    }

    [HttpGet("{ledgerId:guid}")]
    public async Task<IActionResult> GetAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetLedgerQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("{ledgerId:guid}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] UpdateLedgerRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateLedgerCommand(ledgerId, body.Name, body.BaseCurrencyCode, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{ledgerId:guid}/members")]
    public async Task<IActionResult> ListMembersAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListLedgerMembersQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{ledgerId:guid}/members")]
    public async Task<IActionResult> AddMemberAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] AddLedgerMemberRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new AddLedgerMemberCommand(ledgerId, body.UserId, body.Role, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPatch("{ledgerId:guid}/members/{memberId:guid}")]
    public async Task<IActionResult> ChangeMemberRoleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid memberId,
        [FromBody] ChangeLedgerMemberRoleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ChangeLedgerMemberRoleCommand(ledgerId, memberId, body.Role, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpDelete("{ledgerId:guid}/members/{memberId:guid}")]
    public async Task<IActionResult> RemoveMemberAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid memberId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        await commands.SendAsync(new RemoveLedgerMemberCommand(ledgerId, memberId, idempotencyId), cancellationToken).ConfigureAwait(false);
        return NoContentResponse();
    }
}