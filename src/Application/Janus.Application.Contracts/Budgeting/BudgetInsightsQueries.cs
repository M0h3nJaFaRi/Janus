using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Budgeting;

public sealed record GetBudgetRebalancingSuggestionsQuery(Guid LedgerId, Guid BudgetPeriodId) : IQuery<IReadOnlyList<BudgetRebalancingSuggestionDto>>;

public sealed record GetAgeOfMoneyQuery(Guid LedgerId, DateOnly FromInclusive, DateOnly ToInclusive) : IQuery<AgeOfMoneyDto>;