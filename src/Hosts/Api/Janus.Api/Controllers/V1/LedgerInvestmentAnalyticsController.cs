using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Assets.InvestmentAnalytics;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/investment-analytics")]
public sealed class LedgerInvestmentAnalyticsController(IQueryBus queries) : ControllerV1
{
    [HttpGet("personal-return")]
    public async Task<IActionResult> PersonalReturnAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] DateOnly? asOf,
        [FromQuery] Guid[]? assetIds,
        [FromQuery] BenchmarkRateInputDto[] benchmarks,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetPersonalInvestmentReturnQuery(
                ledgerId,
                from,
                to,
                asOf,
                assetIds,
                benchmarks ?? []),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("allocation-analysis")]
    public async Task<IActionResult> AllocationAnalysisAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] GetPortfolioAllocationAnalysisQuery body,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(body with { LedgerId = ledgerId }, cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("portfolio-income")]
    public async Task<IActionResult> PortfolioIncomeAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] Guid[]? dividendCategoryIds,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetPortfolioIncomeQuery(ledgerId, from, to, dividendCategoryIds),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("retirement-simulation")]
    public async Task<IActionResult> RetirementSimulationAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] SimulateRetirementMonteCarloQuery body,
        CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(body, cancellationToken).ConfigureAwait(false));
}