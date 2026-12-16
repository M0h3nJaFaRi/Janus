using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ingestion.Enums;

/// <summary>Typical Iranian bank SMS categories for template matching.</summary>
public enum SmsBankMessageKind : byte
{
    /// <summary>Generic debit from account or card.</summary>
    [Description("برداشت")]
    Withdrawal = 0,

    /// <summary>Credit to account or card.</summary>
    [Description("واریز")]
    Deposit = 1,

    /// <summary>POS or online purchase.</summary>
    [Description("خرید")]
    Purchase = 2,

    /// <summary>Transfer between own accounts or to third party.</summary>
    [Description("انتقال")]
    Transfer = 3,
}