namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Budget period summary with inclusive Gregorian bounds.
/// </summary>
public sealed record BudgetPeriodDto(
    Guid Id,
    Guid LedgerId,
    BudgetPeriodCalendarKindApi CalendarKind,
    int JalaliYear,
    int JalaliMonth,
    DateOnly StartOn,
    DateOnly EndOn,
    IReadOnlyList<BudgetCategoryAllocationDto> Allocations);