using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Events;

/// <summary>
/// Raised when a budget period is created.
/// </summary>
public sealed record BudgetPeriodCreatedEvent(Guid LedgerId, Guid BudgetPeriodId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);