using System.ComponentModel;

namespace Janus.Application.Contracts.CustomFields.Enums;

/// <summary>
/// API surface for custom field target entities.
/// </summary>
public enum CustomFieldAppliesToApi : byte
{
    [Description("تراکنش")]
    LedgerTransaction = 0,
}