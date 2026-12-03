using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Budgeting.MonthLock;

public sealed record LockBudgetMonthCommand(Guid LedgerId, Guid PeriodId, Guid IdempotencyId) : IIdempotentCommand<BudgetMonthLockDto>;