namespace Janus.Application.Contracts.Budgeting;

/// <summary>
/// Per-ledger budget calendar settings.
/// </summary>
public sealed record BudgetLedgerSettingsDto(
    Guid LedgerId,
    BudgetPeriodCalendarKindApi CalendarKind);