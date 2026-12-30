using System.ComponentModel;

namespace Janus.Application.Contracts.CustomReports.Enums;

/// <summary>
/// Allow-listed grouping dimensions for RPT-12.
/// </summary>
public enum CustomReportDimensionApi : byte
{
    [Description("سال وقوع")]
    OccurredYear = 0,

    [Description("ماه وقوع")]
    OccurredMonth = 1,

    [Description("نوع تراکنش")]
    TransactionKind = 2,

    [Description("ارز")]
    CurrencyCode = 3,

    [Description("دسته اصلی")]
    PrimaryCategoryName = 4,
}