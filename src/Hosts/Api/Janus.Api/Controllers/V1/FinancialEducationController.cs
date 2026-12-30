using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Platform;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("financial-education")]
public sealed class FinancialEducationController(IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetAsync(
        [FromQuery] string context,
        [FromQuery] string locale = "fa",
        CancellationToken cancellationToken = default) =>
        OkResponse(await queries.SendAsync(new GetFinancialEducationContentQuery(context, locale), cancellationToken).ConfigureAwait(false));
}

[ApiRoute("ledgers/{ledgerId:guid}/financial-education")]
public sealed class LedgerFinancialEducationController(IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetForScreenAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] string screen,
        [FromQuery] string locale = "fa",
        CancellationToken cancellationToken = default) =>
        OkResponse(
            await queries.SendAsync(new GetLedgerFinancialEducationContentQuery(ledgerId, screen, locale), cancellationToken)
                .ConfigureAwait(false));
}