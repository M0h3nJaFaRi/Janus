using Janus.Application.Contracts.Budgeting.MonthLock.Enums;

namespace Janus.Application.Contracts.Budgeting.MonthLock;

public sealed record BudgetMonthLockDto(
    Guid Id,
    Guid LedgerId,
    Guid BudgetPeriodId,
    BudgetMonthLockStatusApi Status,
    DateTimeOffset? LockedAtUtc,
    DateTimeOffset? UnlockedAtUtc);

public sealed record BudgetMonthUnlockAuditDto(
    Guid Id,
    Guid BudgetPeriodId,
    string Reason,
    DateTimeOffset UnlockedAtUtc);