using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.CustomReports;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/custom-reports")]
public sealed class LedgerCustomReportsController(IQueryBus queries) : ControllerV1
{
    [HttpGet("catalog")]
    public async Task<IActionResult> CatalogAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new GetCustomReportCatalogQuery(ledgerId), cancellationToken).ConfigureAwait(false));

    [HttpPost("run")]
    public async Task<IActionResult> RunAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CustomReportQuerySpecDto spec,
        CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new RunCustomReportQuery(ledgerId, spec), cancellationToken).ConfigureAwait(false));
}