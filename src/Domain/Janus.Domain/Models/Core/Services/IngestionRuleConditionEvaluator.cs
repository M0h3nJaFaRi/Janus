using System.Globalization;
using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;
using Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Evaluates declarative rule conditions against a transaction snapshot.</summary>
public static class IngestionRuleConditionEvaluator
{
    public static bool Evaluate(IngestionRuleConditionNode node, IngestionRuleEvaluationContext context)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(context);

        return node switch
        {
            IngestionRuleConditionGroup group => EvaluateGroup(group, context),
            IngestionRuleConditionCompare compare => EvaluateCompare(compare, context),
            _ => false,
        };
    }

    private static bool EvaluateGroup(IngestionRuleConditionGroup group, IngestionRuleEvaluationContext context) =>
        group.MatchAll
            ? group.Children.All(child => Evaluate(child, context))
            : group.Children.Any(child => Evaluate(child, context));

    private static bool EvaluateCompare(IngestionRuleConditionCompare compare, IngestionRuleEvaluationContext context) =>
        compare.Field switch
        {
            IngestionRuleConditionField.Amount => CompareDecimal(context.Amount, compare),
            IngestionRuleConditionField.OccurredOn => CompareDate(context.OccurredOn, compare),
            IngestionRuleConditionField.PayeeText => ComparePayeeText(context.PayeeText, compare),
            IngestionRuleConditionField.PrimaryAccountId => CompareUlong(context.PrimaryAccountId, compare),
            IngestionRuleConditionField.CounterAccountId => CompareUlong(context.CounterAccountId, compare),
            IngestionRuleConditionField.CategoryId => CompareCategory(context.CategoryIds, compare),
            IngestionRuleConditionField.TagId => CompareTag(context.TagIds, compare),
            _ => false,
        };

    private static bool CompareDecimal(decimal actual, IngestionRuleConditionCompare compare)
    {
        if (!decimal.TryParse(compare.RawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var expected))
            return false;

        return compare.Operator switch
        {
            IngestionRuleConditionOperator.Equals => actual == expected,
            IngestionRuleConditionOperator.GreaterThanOrEqual => actual >= expected,
            IngestionRuleConditionOperator.LessThanOrEqual => actual <= expected,
            _ => false,
        };
    }

    private static bool CompareDate(DateOnly actual, IngestionRuleConditionCompare compare)
    {
        if (!DateOnly.TryParse(compare.RawValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out var expected))
            return false;

        return compare.Operator switch
        {
            IngestionRuleConditionOperator.Equals => actual == expected,
            IngestionRuleConditionOperator.GreaterThanOrEqual => actual >= expected,
            IngestionRuleConditionOperator.LessThanOrEqual => actual <= expected,
            _ => false,
        };
    }

    private static bool ComparePayeeText(string? actual, IngestionRuleConditionCompare compare)
    {
        if (compare.Operator != IngestionRuleConditionOperator.Contains)
            return false;

        return !string.IsNullOrEmpty(actual)
            && actual.Contains(compare.RawValue, StringComparison.OrdinalIgnoreCase);
    }

    private static bool CompareUlong(ulong actual, IngestionRuleConditionCompare compare)
    {
        if (compare.Operator != IngestionRuleConditionOperator.Equals)
            return false;

        return ulong.TryParse(compare.RawValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out var expected)
            && actual == expected;
    }

    private static bool CompareCategory(IReadOnlyList<Guid> categoryIds, IngestionRuleConditionCompare compare)
    {
        if (compare.Operator != IngestionRuleConditionOperator.Equals)
            return false;

        return Guid.TryParse(compare.RawValue, out var expected)
            && categoryIds.Contains(expected);
    }

    private static bool CompareTag(IReadOnlyList<Guid> tagIds, IngestionRuleConditionCompare compare)
    {
        if (compare.Operator != IngestionRuleConditionOperator.Equals)
            return false;

        return Guid.TryParse(compare.RawValue, out var expected)
            && tagIds.Contains(expected);
    }
}