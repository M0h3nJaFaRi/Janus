namespace Janus.Application.Contracts.Budgeting;

/// <summary>Savings goal response.</summary>
public sealed record BudgetSavingsGoalDto(
    Guid Id,
    Guid LedgerId,
    BudgetSavingsGoalKindApi Kind,
    string Name,
    decimal TargetAmount,
    decimal SavedAmount,
    decimal RemainingToTarget,
    string CurrencyCode,
    DateOnly? TargetDate,
    int Priority,
    int SortOrder,
    decimal? MonthlyContributionCap,
    Guid? GoalTemplateId,
    decimal? SuggestedMonthlyContribution);