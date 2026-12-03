namespace Janus.Application.Contracts.Budgeting;

/// <summary>Goal template response.</summary>
public sealed record BudgetGoalTemplateDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    BudgetSavingsGoalKindApi Kind,
    decimal DefaultTargetAmount,
    int DefaultPriority,
    int SortOrder);