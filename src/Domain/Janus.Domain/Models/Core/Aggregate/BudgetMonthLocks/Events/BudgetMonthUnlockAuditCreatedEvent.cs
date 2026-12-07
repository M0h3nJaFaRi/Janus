using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BudgetMonthLocks.Events;

/// <summary>Raised when an unlock audit row is recorded.</summary>
public sealed record BudgetMonthUnlockAuditCreatedEvent(Guid LedgerId, Guid AuditId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);