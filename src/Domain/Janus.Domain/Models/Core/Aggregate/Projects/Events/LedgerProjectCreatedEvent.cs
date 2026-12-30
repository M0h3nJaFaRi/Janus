using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Projects.Events;

public sealed record LedgerProjectCreatedEvent(Guid LedgerId, Guid ProjectId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);