using Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.ValueObjects;

/// <summary>Parsed rule definition contract (schema version 1).</summary>
public sealed class IngestionRuleDefinition
{
    public IngestionRuleDefinition(
        int schemaVersion,
        IngestionRuleConditionNode rootCondition,
        IReadOnlyList<IngestionRuleActionSpec> actions)
    {
        if (schemaVersion < 1)
            throw new ArgumentOutOfRangeException(nameof(schemaVersion));

        ArgumentNullException.ThrowIfNull(rootCondition);
        ArgumentNullException.ThrowIfNull(actions);

        SchemaVersion = schemaVersion;
        RootCondition = rootCondition;
        Actions = actions;
    }

    public int SchemaVersion { get; }

    public IngestionRuleConditionNode RootCondition { get; }

    public IReadOnlyList<IngestionRuleActionSpec> Actions { get; }
}

/// <summary>Condition group or leaf comparison.</summary>
public abstract class IngestionRuleConditionNode;

public sealed class IngestionRuleConditionGroup : IngestionRuleConditionNode
{
    public IngestionRuleConditionGroup(bool matchAll, IReadOnlyList<IngestionRuleConditionNode> children)
    {
        if (children.Count == 0)
            throw new ArgumentException("Condition group requires at least one child.");

        MatchAll = matchAll;
        Children = children;
    }

  public bool MatchAll { get; }

  public IReadOnlyList<IngestionRuleConditionNode> Children { get; }
}

public sealed class IngestionRuleConditionCompare : IngestionRuleConditionNode
{
    public IngestionRuleConditionCompare(
        IngestionRuleConditionField field,
        IngestionRuleConditionOperator op,
        string rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            throw new ArgumentException("Condition value is required.");

        Field = field;
        Operator = op;
        RawValue = rawValue.Trim();
    }

    public IngestionRuleConditionField Field { get; }

    public IngestionRuleConditionOperator Operator { get; }

    public string RawValue { get; }
}

public sealed class IngestionRuleActionSpec
{
    public IngestionRuleActionSpec(IngestionRuleActionType actionType, IReadOnlyDictionary<string, string> parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ActionType = actionType;
        Parameters = parameters;
    }

    public IngestionRuleActionType ActionType { get; }

    public IReadOnlyDictionary<string, string> Parameters { get; }
}