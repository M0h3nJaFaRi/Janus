using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.OpenApi;
using Janus.Application.Contracts.Obligations.CashFlow;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/cash-flow")]
[Tags(ObligationsApiTags.CashFlow)]
public sealed class LedgerCashFlowForecastController(IQueryBus queries) : ControllerV1
{
    [HttpGet("forecast")]
    public async Task<IActionResult> GetForecastAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? asOfOn,
        [FromQuery] int? horizonDays,
        [FromQuery] bool includeBudgetOverlay = false,
        CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(
            new GetCashFlowForecastQuery(ledgerId, asOfOn, horizonDays, includeBudgetOverlay),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}