using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Ingestion.Rules;
using Janus.Application.Contracts.Ingestion.Rules.CreateIngestionRule;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Repository;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion;

internal sealed class CreateIngestionRuleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateIngestionRuleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateIngestionRuleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateIngestionRuleCommandHandler(
    ILedgerRepository ledgers,
    IIngestionRuleRepository rules,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateIngestionRuleCommand, IngestionRuleSummaryDto>
{
    public async Task<IngestionRuleSummaryDto> HandleAsync(CreateIngestionRuleCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var rule = IngestionRule.Create(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.IsEnabled,
            request.SortOrder,
            request.StopProcessing,
            request.DefinitionJson);

        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return IngestionRuleMapper.ToSummary(rule);
    }
}

internal sealed class ListIngestionRulesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListIngestionRulesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListIngestionRulesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

internal sealed class ListIngestionRulesQueryHandler(IIngestionRuleRepository rules)
    : IQueryHandler<ListIngestionRulesQuery, IReadOnlyList<IngestionRuleSummaryDto>>
{
    public async Task<IReadOnlyList<IngestionRuleSummaryDto>> HandleAsync(
        ListIngestionRulesQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await rules.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return rows
            .OrderBy(r => r.SortOrder)
            .ThenBy(r => r.Id)
            .Select(IngestionRuleMapper.ToSummary)
            .ToList();
    }
}

internal sealed class DryRunIngestionRulesAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DryRunIngestionRulesQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(DryRunIngestionRulesQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser,
            members,
            request.LedgerId,
            cancellationToken,
            LedgerMemberRole.Owner,
            LedgerMemberRole.Editor,
            LedgerMemberRole.Viewer);
}

/// <summary>Dry-run orchestration: read rules, evaluate, return log DTO — no persistence.</summary>
internal sealed class DryRunIngestionRulesQueryHandler(IIngestionRuleRepository rules)
    : IQueryHandler<DryRunIngestionRulesQuery, IngestionRuleDryRunResultDto>
{
    public async Task<IngestionRuleDryRunResultDto> HandleAsync(
        DryRunIngestionRulesQuery request,
        CancellationToken cancellationToken)
    {
        var ledgerRules = await rules.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        var context = new IngestionRuleEvaluationContext(
            request.LedgerId,
            request.LedgerTransactionId,
            request.Amount,
            request.OccurredOn,
            request.PayeeText,
            request.PrimaryAccountId,
            request.CounterAccountId,
            request.CategoryIds,
            request.TagIds);

        var matches = IngestionRulesDryRunEngine.Evaluate(ledgerRules, context);
        return IngestionRuleMapper.ToDryRunResult(request.LedgerId, matches);
    }
}