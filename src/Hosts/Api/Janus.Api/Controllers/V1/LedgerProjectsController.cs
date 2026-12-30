using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Projects;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/projects")]
public sealed class LedgerProjectsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, [FromQuery] bool includeArchived, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new ListLedgerProjectsQuery(ledgerId, includeArchived), cancellationToken).ConfigureAwait(false));

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromRoute] Guid ledgerId, [FromBody] CreateLedgerProjectCommand body, CancellationToken cancellationToken) =>
        OkResponse(await commands.SendAsync(body with { LedgerId = ledgerId }, cancellationToken).ConfigureAwait(false));

    [HttpPut("{projectId:guid}")]
    public async Task<IActionResult> UpdateAsync([FromRoute] Guid ledgerId, [FromRoute] Guid projectId, [FromBody] UpdateLedgerProjectCommand body, CancellationToken cancellationToken) =>
        OkResponse(await commands.SendAsync(body with { LedgerId = ledgerId, ProjectId = projectId }, cancellationToken).ConfigureAwait(false));

    [HttpPost("{projectId:guid}/archive")]
    public async Task<IActionResult> ArchiveAsync([FromRoute] Guid ledgerId, [FromRoute] Guid projectId, CancellationToken cancellationToken) =>
        OkResponse(await commands.SendAsync(new ArchiveLedgerProjectCommand(ledgerId, projectId), cancellationToken).ConfigureAwait(false));

    [HttpGet("{projectId:guid}/rollup")]
    public async Task<IActionResult> RollupAsync([FromRoute] Guid ledgerId, [FromRoute] Guid projectId, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new GetLedgerProjectRollupQuery(ledgerId, projectId), cancellationToken).ConfigureAwait(false));

    [HttpPost("transactions/{ledgerTransactionId:guid}/assign")]
    public async Task<IActionResult> AssignTransactionAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid ledgerTransactionId,
        [FromBody] AssignLedgerTransactionProjectCommand body,
        CancellationToken cancellationToken) =>
        OkResponse(await commands.SendAsync(
            body with { LedgerId = ledgerId, LedgerTransactionId = ledgerTransactionId },
            cancellationToken).ConfigureAwait(false));
}