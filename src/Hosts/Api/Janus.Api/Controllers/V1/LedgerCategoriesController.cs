using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Categories.CreateCategory;
using Janus.Application.Contracts.Categories.ListCategories;
using Janus.Application.Contracts.Categories.UpdateCategory;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/categories")]
public sealed class LedgerCategoriesController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListTransactionCategoriesQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateCategoryRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateTransactionCategoryCommand(ledgerId, body.Name, body.ParentId, body.SortOrder, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPut("{categoryId:guid}")]
    public async Task<IActionResult> UpdateAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid categoryId,
        [FromBody] UpdateCategoryRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateTransactionCategoryCommand(ledgerId, categoryId, body.Name, body.ParentId, body.SortOrder, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateCategoryRequest(string Name, Guid? ParentId, int SortOrder);

    public sealed record UpdateCategoryRequest(string Name, Guid? ParentId, int SortOrder);
}