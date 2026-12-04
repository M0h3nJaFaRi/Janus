using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.BulkIssuedChequeSeries;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/issued-cheques/bulk-series")]
[Tags(ObligationsApiTags.Obligations)]
public sealed class LedgerBulkIssuedChequeSeriesController(ICommandBus commands) : ControllerV1
{
    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateBulkIssuedChequeSeriesRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateBulkIssuedChequeSeriesCommand(
                ledgerId,
                body.TitlePrefix,
                body.ObligationAccountId,
                body.CurrencyCode,
                body.Amount,
                body.Count,
                body.FirstDueOn,
                body.IntervalDays,
                body.ChequeBookId,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }
}