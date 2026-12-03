namespace Janus.Domain.Models.Core.Aggregate.BudgetGoals.Enums;

/// <summary>
/// Savings goal classification (BUD-04..08).
/// </summary>
public enum BudgetSavingsGoalKind : byte
{
    /// <summary>General savings target (BUD-04).</summary>
    Standard = 0,

    /// <summary>Emergency reserve goal (BUD-05).</summary>
    EmergencyFund = 1,

    /// <summary>Non-monthly expense reserve (BUD-08).</summary>
    SinkingFund = 2,
}