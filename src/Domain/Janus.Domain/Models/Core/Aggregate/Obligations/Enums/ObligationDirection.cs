using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Obligations.Enums;

/// <summary>Whether cash is expected to leave or enter the ledger.</summary>
public enum ObligationDirection : byte
{
    /// <summary>Ledger will pay (loan, payable).</summary>
    [Description("پرداختی")]
    Payable = 0,

    /// <summary>Ledger will receive (receivable debt).</summary>
    [Description("دریافتی")]
    Receivable = 1,
}