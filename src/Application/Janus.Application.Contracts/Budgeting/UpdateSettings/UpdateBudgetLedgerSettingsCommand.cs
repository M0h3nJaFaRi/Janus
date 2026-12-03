using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Budgeting;

namespace Janus.Application.Contracts.Budgeting.UpdateSettings;

public sealed record UpdateBudgetLedgerSettingsCommand(
    Guid LedgerId,
    BudgetPeriodCalendarKindApi CalendarKind,
    Guid IdempotencyId) : IIdempotentCommand<BudgetLedgerSettingsDto>;