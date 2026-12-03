using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed record ListBudgetSavingsGoalsQuery(Guid LedgerId) : IQuery<IReadOnlyList<BudgetSavingsGoalDto>>;