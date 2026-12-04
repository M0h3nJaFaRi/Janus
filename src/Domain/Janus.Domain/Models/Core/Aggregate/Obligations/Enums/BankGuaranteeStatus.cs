using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Lifecycle for bank guarantees (OBL-05).</summary>
public enum BankGuaranteeStatus : byte
{
    [Description("صدور")]
    Issued = 1,

    [Description("فعال")]
    Active = 2,

    [Description("منقضی")]
    Expired = 3,

    [Description("آزاد شده")]
    Released = 4,
}