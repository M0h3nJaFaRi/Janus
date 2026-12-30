using System.ComponentModel;

namespace Janus.Application.Contracts.CustomReports.Enums;

/// <summary>
/// Allow-listed measures for RPT-12.
/// </summary>
public enum CustomReportMeasureApi : byte
{
    [Description("جمع مبلغ")]
    AmountSum = 0,

    [Description("تعداد تراکنش")]
    TransactionCount = 1,
}