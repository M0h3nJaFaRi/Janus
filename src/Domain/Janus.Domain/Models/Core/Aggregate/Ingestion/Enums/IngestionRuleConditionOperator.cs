using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Comparison operator for a rule condition leaf.</summary>
public enum IngestionRuleConditionOperator : byte
{
    [Description("برابر")]
    Equals = 0,

    [Description("بزرگ‌تر مساوی")]
    GreaterThanOrEqual = 1,

    [Description("کوچک‌تر مساوی")]
    LessThanOrEqual = 2,

    [Description("شامل")]
    Contains = 3,
}