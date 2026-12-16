using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.BulkEdits.Events;

public sealed record LedgerBulkEditSessionEditedEvent(
    Guid LedgerId,
    Guid SessionId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);