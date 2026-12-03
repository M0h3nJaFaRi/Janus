using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Events;

public sealed record BudgetMonthUnlockedEvent(
    Guid LedgerId,
    Guid BudgetMonthLockId,
    Guid BudgetPeriodId,
    string Reason,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);