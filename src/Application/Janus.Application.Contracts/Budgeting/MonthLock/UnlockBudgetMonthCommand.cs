using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.MonthLock;

public sealed record UnlockBudgetMonthCommand(
    Guid LedgerId,
    Guid PeriodId,
    string Reason,
    Guid IdempotencyId) : IIdempotentCommand<BudgetMonthLockDto>;