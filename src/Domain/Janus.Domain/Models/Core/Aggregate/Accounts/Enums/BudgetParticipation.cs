using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

/// <summary>Whether an asset account participates in envelope/cash-flow budgeting (LED-11).</summary>
public enum BudgetParticipation : byte
{
    /// <summary>Liquid and budgeted; counts toward cash-flow forecast opening pool.</summary>
    [Description("داخل بودجه")]
    OnBudget = 0,

    /// <summary>Tracked for net worth only; excluded from budget cash pool.</summary>
    [Description("خارج از بودجه")]
    OffBudget = 1,
}