namespace Janus.Application.Contracts.Budgeting;

/// <summary>Round-up rule response (BUD-06).</summary>
public sealed record BudgetRoundUpRuleDto(
    Guid LedgerId,
    bool IsEnabled,
    decimal RoundUpIncrement,
    Guid? DestinationGoalId);