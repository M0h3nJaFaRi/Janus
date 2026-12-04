using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Tags.CreateTag;
using Janus.Application.Contracts.Tags.ListTags;
using Janus.Application.Contracts.Tags.SetTaxDeductible;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/tags")]
public sealed class LedgerTagsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListTransactionTagsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateTagRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateTransactionTagCommand(ledgerId, body.Name, body.IsTaxDeductible, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPut("{tagId:guid}/tax-deductible")]
    public async Task<IActionResult> SetTaxDeductibleAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid tagId,
        [FromBody] SetTagTaxDeductibleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new SetTransactionTagTaxDeductibleCommand(ledgerId, tagId, body.IsTaxDeductible, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateTagRequest(string Name, bool IsTaxDeductible = false);

    public sealed record SetTagTaxDeductibleRequest(bool IsTaxDeductible);
}