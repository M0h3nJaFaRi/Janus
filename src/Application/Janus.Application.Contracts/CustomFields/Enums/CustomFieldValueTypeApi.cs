using System.ComponentModel;

namespace Janus.Application.Contracts.CustomFields.Enums;

/// <summary>
/// API surface for custom field value types (LED-13).
/// </summary>
public enum CustomFieldValueTypeApi : byte
{
    [Description("متن")]
    Text = 0,

    [Description("عدد")]
    Number = 1,

    [Description("بله/خیر")]
    Boolean = 2,

    [Description("تاریخ")]
    Date = 3,

    [Description("انتخاب تکی")]
    SingleSelect = 4,
}