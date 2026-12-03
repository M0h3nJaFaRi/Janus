using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.LedgerTransactions.Classification;
using Janus.Application.Contracts.LedgerTransactions.Classification.GetClassification;
using Janus.Application.Contracts.LedgerTransactions.Classification.SetClassification;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/transactions/{transactionId:guid}/classification")]
public sealed class LedgerTransactionClassificationController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid transactionId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetLedgerTransactionClassificationQuery(ledgerId, transactionId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut]
    public async Task<IActionResult> SetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid transactionId,
        [FromBody] SetClassificationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new SetLedgerTransactionClassificationCommand(
                ledgerId,
                transactionId,
                body.Splits,
                body.TagIds,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record SetClassificationRequest(
        IReadOnlyList<LedgerTransactionCategorySplitDto> Splits,
        IReadOnlyList<Guid> TagIds);
}