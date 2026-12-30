namespace Janus.Application.Contracts.Budgeting;

public sealed record BudgetRebalancingSuggestionDto(
    Guid FromCategoryId,
    Guid ToCategoryId,
    decimal SuggestedMoveAmount,
    string Rationale);

public sealed record AgeOfMoneyDto(int AgeOfMoneyDays, decimal UnmatchedOutflow, decimal UnmatchedInflow);