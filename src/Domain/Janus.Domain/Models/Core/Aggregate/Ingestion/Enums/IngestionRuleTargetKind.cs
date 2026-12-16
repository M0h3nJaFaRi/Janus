using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Entity kind evaluated by the rules engine.</summary>
public enum IngestionRuleTargetKind : byte
{
    [Description("تراکنش دفتر")]
    LedgerTransaction = 0,
}