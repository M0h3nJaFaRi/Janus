using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BulkEdits.Events;

public sealed record LedgerBulkEditSessionCreatedEvent(
    Guid LedgerId,
    Guid SessionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);