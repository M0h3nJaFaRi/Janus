namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Budget envelope summary.
/// </summary>
public sealed record BudgetEnvelopeDto(
    Guid Id,
    Guid LedgerId,
    string Name,
    Guid? CategoryId,
    int SortOrder);