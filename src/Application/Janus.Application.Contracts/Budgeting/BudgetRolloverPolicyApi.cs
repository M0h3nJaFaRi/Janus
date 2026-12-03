namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// API surface for category rollover policy (ADR 0009).
/// </summary>
public enum BudgetRolloverPolicyApi : byte
{
    Reset = 0,
    CarryPositive = 1,
    CarryNegative = 2,
    CarryBoth = 3,
}