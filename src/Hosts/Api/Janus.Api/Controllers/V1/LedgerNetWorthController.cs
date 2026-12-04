using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Reporting.NetWorth;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/net-worth")]
public sealed class LedgerNetWorthController(IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? asOf,
        [FromQuery] DateOnly? inflationBaseOn,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetNetWorthReportQuery(ledgerId, asOf, inflationBaseOn),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}