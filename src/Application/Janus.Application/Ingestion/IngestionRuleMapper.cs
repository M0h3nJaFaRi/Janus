using Janus.Application.Contracts.Ingestion.Rules;
using Janus.Application.Contracts.Ingestion.Rules.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion;

internal static class IngestionRuleMapper
{
    public static IngestionRuleSummaryDto ToSummary(IngestionRule rule) =>
        new(rule.Id, rule.Name, rule.IsEnabled, rule.SortOrder, rule.StopProcessing);

    public static IngestionRuleDryRunResultDto ToDryRunResult(
        Guid ledgerId,
        IReadOnlyList<IngestionRuleDryRunMatch> matches) =>
        new(
            ledgerId,
            DryRun: true,
            matches.Select(ToDryRunMatch).ToList());

    private static IngestionRuleDryRunMatchDto ToDryRunMatch(IngestionRuleDryRunMatch match) =>
        new(
            match.RuleId,
            match.RuleName,
            match.StopProcessing,
            match.ProposedActions.Select(ToActionDto).ToList());

    private static ProposedIngestionRuleActionDto ToActionDto(IngestionRuleActionSpec spec) =>
        new(ToApi(spec.ActionType), spec.Parameters);

    private static IngestionRuleActionTypeApi ToApi(IngestionRuleActionType type) =>
        type switch
        {
            IngestionRuleActionType.SetCategory => IngestionRuleActionTypeApi.SetCategory,
            IngestionRuleActionType.AddTag => IngestionRuleActionTypeApi.AddTag,
            IngestionRuleActionType.SplitByCategory => IngestionRuleActionTypeApi.SplitByCategory,
            IngestionRuleActionType.AssignBudgetEnvelope => IngestionRuleActionTypeApi.AssignBudgetEnvelope,
            IngestionRuleActionType.AssignProject => IngestionRuleActionTypeApi.AssignProject,
            IngestionRuleActionType.EmitWebhook => IngestionRuleActionTypeApi.EmitWebhook,
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };
}