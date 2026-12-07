using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Events;

/// <summary>Raised when a cheque book is soft-deleted.</summary>
public sealed record ChequeBookDeletedEvent(
    Guid LedgerId,
    Guid ChequeBookId,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);