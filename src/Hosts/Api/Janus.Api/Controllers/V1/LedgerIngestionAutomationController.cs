using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ingestion.Automation;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/ingestion")]
public sealed class LedgerIngestionAutomationController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet("recurring-suggestions")]
    public async Task<IActionResult> ListRecurringAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListRecurringSuggestionsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("recurring-suggestions/refresh")]
    public async Task<IActionResult> RefreshRecurringAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] RefreshRecurringRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new RefreshRecurringSuggestionsCommand(
                ledgerId,
                body.AmountToleranceRatio,
                body.CadenceToleranceDays,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("recurring-suggestions/{suggestionId:guid}/dismiss")]
    public async Task<IActionResult> DismissRecurringAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid suggestionId,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new DismissRecurringSuggestionCommand(ledgerId, suggestionId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("reconciliation/sessions")]
    public async Task<IActionResult> OpenReconciliationAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] OpenReconciliationRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new OpenReconciliationSessionCommand(
                ledgerId,
                body.LiquidAccountId,
                body.StatementEndingOn,
                body.StatementEndingBalance,
                body.CurrencyCode,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("reconciliation/sessions/{sessionId:guid}")]
    public async Task<IActionResult> GetReconciliationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid sessionId,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetReconciliationSessionQuery(ledgerId, sessionId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("reconciliation/sessions/{sessionId:guid}/mark-cleared")]
    public async Task<IActionResult> MarkClearedAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid sessionId,
        [FromBody] MarkClearedRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new MarkReconciliationClearedCommand(
                ledgerId,
                sessionId,
                body.LedgerTransactionId,
                body.ClearedOn,
                HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("anomaly-flags")]
    public async Task<IActionResult> ListAnomaliesAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListAnomalyFlagsQuery(ledgerId), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("anomaly-flags/scan")]
    public async Task<IActionResult> ScanAnomaliesAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] ScanAnomaliesRequest body,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new ScanIngestionAnomaliesCommand(ledgerId, body.DuplicateWindowDays, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("anomaly-flags/{flagId:guid}/dismiss")]
    public async Task<IActionResult> DismissAnomalyAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid flagId,
        CancellationToken cancellationToken)
    {
        var result = await commands.SendAsync(
            new DismissAnomalyFlagCommand(ledgerId, flagId, HttpContext.RequireIdempotencyId()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record RefreshRecurringRequest(decimal AmountToleranceRatio = 0.05m, int CadenceToleranceDays = 3);
    public sealed record OpenReconciliationRequest(ulong LiquidAccountId, DateOnly StatementEndingOn, decimal StatementEndingBalance, string CurrencyCode);
    public sealed record MarkClearedRequest(Guid LedgerTransactionId, DateOnly ClearedOn);
    public sealed record ScanAnomaliesRequest(int DuplicateWindowDays = 3);
}