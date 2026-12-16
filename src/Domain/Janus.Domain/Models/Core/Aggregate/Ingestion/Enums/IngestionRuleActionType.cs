using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Declarative rule action kinds (ING-03).</summary>
public enum IngestionRuleActionType : byte
{
    [Description("تعیین دسته")]
    SetCategory = 0,

    [Description("افزودن برچسب")]
    AddTag = 1,

    [Description("تقسیم دسته")]
    SplitByCategory = 2,

    [Description("پاکت بودجه")]
    AssignBudgetEnvelope = 3,

    [Description("پروژه")]
    AssignProject = 4,

    [Description("وب‌هوک")]
    EmitWebhook = 5,
}