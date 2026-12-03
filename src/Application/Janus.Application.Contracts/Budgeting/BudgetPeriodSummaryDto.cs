namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Budget period without allocation children (list view).
/// </summary>
public sealed record BudgetPeriodSummaryDto(
    Guid Id,
    Guid LedgerId,
    BudgetPeriodCalendarKindApi CalendarKind,
    int JalaliYear,
    int JalaliMonth,
    DateOnly StartOn,
    DateOnly EndOn);