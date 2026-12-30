using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Reporting;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/reporting")]
public sealed class LedgerReportingInsightsController(IQueryBus queries) : ControllerV1
{
    [HttpGet("health-score")]
    public async Task<IActionResult> HealthScoreAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new GetFinancialHealthScoreQuery(ledgerId), cancellationToken).ConfigureAwait(false));

    [HttpGet("summaries")]
    public async Task<IActionResult> SummariesAsync([FromRoute] Guid ledgerId, [FromQuery] string? periodKind, [FromQuery] int take = 12, CancellationToken cancellationToken = default) =>
        OkResponse(await queries.SendAsync(new ListLedgerFinancialSummariesQuery(ledgerId, periodKind, take), cancellationToken).ConfigureAwait(false));
}