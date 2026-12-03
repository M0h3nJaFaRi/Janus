namespace Janus.Application.Contracts.Budgeting;

/// <summary>Emergency fund snapshot (BUD-05).</summary>
public sealed record EmergencyFundStatusDto(
    Guid LedgerId,
    decimal MonthlyBaseline,
    int TargetMonths,
    decimal ComputedTargetAmount,
    Guid? EmergencyFundGoalId,
    decimal? SavedAmount,
    decimal? RemainingToTarget);