using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Obligations.CashFlow;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/obligations/ras-giri")]
public sealed class LedgerObligationRasGiriController(IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetLedgerChequesAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? referenceOn,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetLedgerChequesRasGiriQuery(ledgerId, referenceOn),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("selected")]
    public async Task<IActionResult> GetSelectedAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RasGiriSelectedRequest body,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetObligationsRasGiriQuery(ledgerId, body.ReferenceOn, body.ObligationIds),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}

public sealed record RasGiriSelectedRequest(DateOnly ReferenceOn, IReadOnlyList<Guid> ObligationIds);