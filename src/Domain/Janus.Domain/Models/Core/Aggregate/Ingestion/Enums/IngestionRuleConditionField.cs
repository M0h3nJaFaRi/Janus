using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Transaction fields available to rule conditions (ING-03 B2).</summary>
public enum IngestionRuleConditionField : byte
{
    [Description("مبلغ")]
    Amount = 0,

    [Description("تاریخ")]
    OccurredOn = 1,

    [Description("شرح / پذیرنده")]
    PayeeText = 2,

    [Description("حساب اصلی")]
    PrimaryAccountId = 3,

    [Description("حساب طرف")]
    CounterAccountId = 4,

    [Description("دسته")]
    CategoryId = 5,

    [Description("برچسب")]
    TagId = 6,
}