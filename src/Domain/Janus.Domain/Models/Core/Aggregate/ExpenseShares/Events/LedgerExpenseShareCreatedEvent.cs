using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares.Events;

public sealed record LedgerExpenseShareCreatedEvent(Guid LedgerId, Guid ExpenseShareId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);