namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Planned allocation for one category in a period.
/// </summary>
public sealed record BudgetCategoryAllocationDto(
    Guid Id,
    Guid CategoryId,
    decimal PlannedAmount,
    string CurrencyCode,
    BudgetRolloverPolicyApi RolloverPolicy,
    decimal RolloverCarryIn);