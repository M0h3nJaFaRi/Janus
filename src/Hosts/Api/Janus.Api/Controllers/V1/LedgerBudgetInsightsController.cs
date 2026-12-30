using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Budgeting;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/budgeting/insights")]
public sealed class LedgerBudgetInsightsController(IQueryBus queries) : ControllerV1
{
    [HttpGet("rebalancing")]
    public async Task<IActionResult> RebalancingAsync([FromRoute] Guid ledgerId, [FromQuery] Guid budgetPeriodId, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new GetBudgetRebalancingSuggestionsQuery(ledgerId, budgetPeriodId), cancellationToken).ConfigureAwait(false));

    [HttpGet("age-of-money")]
    public async Task<IActionResult> AgeOfMoneyAsync([FromRoute] Guid ledgerId, [FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new GetAgeOfMoneyQuery(ledgerId, from, to), cancellationToken).ConfigureAwait(false));
}