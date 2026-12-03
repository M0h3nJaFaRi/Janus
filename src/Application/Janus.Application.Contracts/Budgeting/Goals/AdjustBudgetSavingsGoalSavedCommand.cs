using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed record AdjustBudgetSavingsGoalSavedCommand(
    Guid LedgerId,
    Guid GoalId,
    decimal SavedAmount,
    Guid IdempotencyId) : IIdempotentCommand<BudgetSavingsGoalDto>;