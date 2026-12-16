using Janus.Domain.Models.Core.Aggregate.Ingestion;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Evaluates ordered rules without mutating ledger state (ING-03 dry-run).</summary>
public static class IngestionRulesDryRunEngine
{
    public static IReadOnlyList<IngestionRuleDryRunMatch> Evaluate(
        IReadOnlyList<IngestionRule> rules,
        IngestionRuleEvaluationContext context)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(context);

        var matches = new List<IngestionRuleDryRunMatch>();

        foreach (var rule in rules.OrderBy(r => r.SortOrder).ThenBy(r => r.Id))
        {
            if (!rule.IsEnabled)
                continue;

            var definition = rule.GetDefinition();
            if (!IngestionRuleConditionEvaluator.Evaluate(definition.RootCondition, context))
                continue;

            matches.Add(new IngestionRuleDryRunMatch(rule.Id, rule.Name, rule.StopProcessing, definition.Actions));

            if (rule.StopProcessing)
                break;
        }

        return matches;
    }
}

/// <summary>One matched rule and its proposed actions.</summary>
public sealed record IngestionRuleDryRunMatch(
    Guid RuleId,
    string RuleName,
    bool StopProcessing,
    IReadOnlyList<IngestionRuleActionSpec> ProposedActions);