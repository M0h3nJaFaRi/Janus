using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Discriminator for obligation specialization (M3).</summary>
public enum ObligationKind : byte
{
    /// <summary>Fixed schedule of installment lines (OBL-01 / OBL-14).</summary>
    [Description("اقساط")]
    InstallmentPlan = 1,
}