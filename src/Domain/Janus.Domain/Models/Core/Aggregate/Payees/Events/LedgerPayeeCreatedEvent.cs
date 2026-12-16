using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Payees.Events;

public sealed record LedgerPayeeCreatedEvent(Guid LedgerId, Guid PayeeId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);