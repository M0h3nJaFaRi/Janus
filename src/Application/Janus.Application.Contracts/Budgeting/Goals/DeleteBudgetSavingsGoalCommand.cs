using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed record DeleteBudgetSavingsGoalCommand(Guid LedgerId, Guid GoalId, Guid IdempotencyId) : IIdempotentCommand<bool>;