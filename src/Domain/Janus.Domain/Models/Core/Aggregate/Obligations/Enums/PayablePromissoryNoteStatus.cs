using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle for payable promissory notes (OBL-04).</summary>
public enum PayablePromissoryNoteStatus : byte
{
    [Description("پیش‌نویس")]
    Draft = 1,

    [Description("صادر شده")]
    Issued = 2,

    [Description("سررسید")]
    Due = 3,

    [Description("تسویه شده")]
    Settled = 4,

    [Description("نکول")]
    Defaulted = 5,

    [Description("باطل")]
    Cancelled = 6,
}