using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Projects.Events;

public sealed record LedgerProjectEditedEvent(Guid LedgerId, Guid ProjectId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);