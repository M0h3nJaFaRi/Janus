using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Entities.Events;

/// <summary>Raised when a cheque leaf is soft-deleted.</summary>
public sealed record ChequeLeafDeletedEvent(
    Guid LedgerId,
    Guid ChequeBookId,
    Guid ChequeLeafId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);