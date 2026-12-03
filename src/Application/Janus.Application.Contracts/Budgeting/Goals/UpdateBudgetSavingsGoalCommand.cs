using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed record UpdateBudgetSavingsGoalCommand(
    Guid LedgerId,
    Guid GoalId,
    string Name,
    decimal TargetAmount,
    DateOnly? TargetDate,
    int Priority,
    int SortOrder,
    decimal? MonthlyContributionCap,
    Guid IdempotencyId) : IIdempotentCommand<BudgetSavingsGoalDto>;