namespace Janus.Application.Contracts.Ingestion.Rules.Enums;

public enum IngestionRuleActionTypeApi : byte
{
    SetCategory = 0,
    AddTag = 1,
    SplitByCategory = 2,
    AssignBudgetEnvelope = 3,
    AssignProject = 4,
    EmitWebhook = 5,
}