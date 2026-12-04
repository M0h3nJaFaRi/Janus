using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.ChequeBooks;
using Janus.Application.Contracts.Obligations.CreateChequeBook;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/cheque-books")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerChequeBookObligationsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateChequeBookRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateChequeBookCommand(
                ledgerId,
                body.Title,
                body.SerialStart,
                body.LeafCount,
                body.BankName,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListChequeBooksQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{chequeBookId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid chequeBookId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetChequeBookQuery(ledgerId, chequeBookId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{chequeBookId:guid}/leaves/{chequeLeafId:guid}/spoil")]
    public async Task<IActionResult> SpoilLeafAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid chequeBookId,
        [FromRoute] Guid chequeLeafId,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new SpoilChequeLeafCommand(ledgerId, chequeBookId, chequeLeafId, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}