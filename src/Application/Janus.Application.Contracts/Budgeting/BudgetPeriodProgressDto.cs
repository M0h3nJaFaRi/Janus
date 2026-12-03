namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Period progress for monthly category budgets and envelopes (BUD-01, BUD-02, BUD-03).
/// </summary>
public sealed record BudgetPeriodProgressDto(
    Guid PeriodId,
    Guid LedgerId,
    DateOnly StartOn,
    DateOnly EndOn,
    IReadOnlyList<decimal> CapWarningThresholdPercents,
    IReadOnlyList<CategoryBudgetProgressDto> Categories,
    IReadOnlyList<EnvelopeBudgetProgressDto> Envelopes);

/// <summary>
/// Category monthly budget progress against ledger expense activity.
/// </summary>
public sealed record CategoryBudgetProgressDto(
    Guid CategoryId,
    Guid AllocationId,
    decimal PlannedAmount,
    decimal RolloverCarryIn,
    decimal EffectiveCeiling,
    decimal ActivityAmount,
    decimal Remaining,
    decimal? ProgressPercent,
    bool IsOverCap,
    string CurrencyCode);

/// <summary>
/// Envelope assignment progress for the period.
/// </summary>
public sealed record EnvelopeBudgetProgressDto(
    Guid EnvelopeId,
    string EnvelopeName,
    Guid? CategoryId,
    decimal AssignedAmount,
    decimal ActivityAmount,
    decimal Available,
    decimal? ProgressPercent,
    bool IsOverAssigned,
    string CurrencyCode);