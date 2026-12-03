using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed record CreateBudgetSavingsGoalCommand(
    Guid LedgerId,
    BudgetSavingsGoalKindApi Kind,
    string Name,
    decimal TargetAmount,
    decimal SavedAmount,
    DateOnly? TargetDate,
    int Priority,
    int SortOrder,
    decimal? MonthlyContributionCap,
    Guid? GoalTemplateId,
    Guid IdempotencyId) : IIdempotentCommand<BudgetSavingsGoalDto>;