using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle for receivable promissory notes (OBL-04).</summary>
public enum ReceivablePromissoryNoteStatus : byte
{
    [Description("دریافت شده")]
    Received = 1,

    [Description("سررسید")]
    Due = 2,

    [Description("وصول شده")]
    Collected = 3,

    [Description("نکول")]
    Defaulted = 4,

    [Description("مسترد")]
    Returned = 5,
}