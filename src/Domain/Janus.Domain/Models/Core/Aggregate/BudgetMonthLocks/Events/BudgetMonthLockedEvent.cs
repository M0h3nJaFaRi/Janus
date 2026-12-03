using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Events;

public sealed record BudgetMonthLockedEvent(
    Guid LedgerId,
    Guid BudgetMonthLockId,
    Guid BudgetPeriodId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);