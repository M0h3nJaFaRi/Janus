using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ExpenseShares.Events;

public sealed record LedgerExpenseSettlementRecordedEvent(Guid LedgerId, Guid SettlementId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);