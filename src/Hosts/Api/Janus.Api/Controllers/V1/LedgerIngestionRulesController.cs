using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Ingestion.Rules;
using Janus.Application.Contracts.Ingestion.Rules.CreateIngestionRule;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>ING-03 ledger ingestion rules.</summary>
[ApiRoute("ledgers/{ledgerId:guid}/ingestion/rules")]
public sealed class LedgerIngestionRulesController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync([FromRoute] Guid ledgerId, CancellationToken cancellationToken)
    {
        var result = await queries
            .SendAsync(new ListIngestionRulesQuery(ledgerId), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateIngestionRuleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateIngestionRuleCommand(
                ledgerId,
                body.Name,
                body.IsEnabled,
                body.SortOrder,
                body.StopProcessing,
                body.DefinitionJson,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("dry-run")]
    public async Task<IActionResult> DryRunAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] DryRunIngestionRulesRequest body,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new DryRunIngestionRulesQuery(
                ledgerId,
                body.LedgerTransactionId,
                body.Amount,
                body.OccurredOn,
                body.PayeeText,
                body.PrimaryAccountId,
                body.CounterAccountId,
                body.CategoryIds ?? Array.Empty<Guid>(),
                body.TagIds ?? Array.Empty<Guid>()),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    public sealed record CreateIngestionRuleRequest(
        string Name,
        bool IsEnabled,
        ushort SortOrder,
        bool StopProcessing,
        string DefinitionJson);

    public sealed record DryRunIngestionRulesRequest(
        Guid? LedgerTransactionId,
        decimal Amount,
        DateOnly OccurredOn,
        string? PayeeText,
        ulong PrimaryAccountId,
        ulong CounterAccountId,
        IReadOnlyList<Guid>? CategoryIds,
        IReadOnlyList<Guid>? TagIds);
}