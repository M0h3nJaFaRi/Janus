using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.CustomFields.Enums;

/// <summary>
/// Supported custom field value types (LED-13).
/// </summary>
public enum CustomFieldValueType : byte
{
    /// <summary>Free text up to 500 characters.</summary>
    [Description("متن")]
    Text = 0,

    /// <summary>Decimal quantity (28,8).</summary>
    [Description("عدد")]
    Number = 1,

    /// <summary>True/false flag.</summary>
    [Description("بله/خیر")]
    Boolean = 2,

    /// <summary>Civil date without time zone.</summary>
    [Description("تاریخ")]
    Date = 3,

    /// <summary>One option from the definition option list.</summary>
    [Description("انتخاب تکی")]
    SingleSelect = 4,
}