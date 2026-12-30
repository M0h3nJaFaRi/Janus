using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Planning;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/planning")]
public sealed class LedgerPlanningController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("safe-to-spend")]
    public async Task<IActionResult> SafeToSpendAsync([FromRoute] Guid ledgerId, [FromQuery] GetSafeToSpendQuery query, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(query with { LedgerId = ledgerId }, cancellationToken).ConfigureAwait(false));

    [HttpGet("loan-simulation")]
    public async Task<IActionResult> LoanSimulationAsync([FromQuery] SimulateLoanQuery query, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(query, cancellationToken).ConfigureAwait(false));

    [HttpPost("debt-payoff")]
    public async Task<IActionResult> DebtPayoffAsync([FromBody] PlanDebtPayoffQuery query, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(query, cancellationToken).ConfigureAwait(false));

    [HttpGet("wishlist")]
    public async Task<IActionResult> ListWishlistAsync([FromRoute] Guid ledgerId, [FromQuery] bool includePurchased, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(new ListPlanningWishlistItemsQuery(ledgerId, includePurchased), cancellationToken).ConfigureAwait(false));

    [HttpPost("wishlist")]
    public async Task<IActionResult> CreateWishlistItemAsync([FromRoute] Guid ledgerId, [FromBody] CreatePlanningWishlistItemCommand body, CancellationToken cancellationToken) =>
        OkResponse(await commands.SendAsync(body with { LedgerId = ledgerId }, cancellationToken).ConfigureAwait(false));

    [HttpGet("irregular-income-smoothing")]
    public async Task<IActionResult> IrregularIncomeAsync([FromRoute] Guid ledgerId, [FromQuery] int windowMonths = 6, CancellationToken cancellationToken = default) =>
        OkResponse(await queries.SendAsync(new GetIrregularIncomeSmoothingQuery(ledgerId, windowMonths), cancellationToken).ConfigureAwait(false));

    [HttpPost("what-if")]
    public async Task<IActionResult> WhatIfAsync([FromRoute] Guid ledgerId, [FromBody] RunWhatIfScenarioQuery body, CancellationToken cancellationToken) =>
        OkResponse(await queries.SendAsync(body with { LedgerId = ledgerId }, cancellationToken).ConfigureAwait(false));
}