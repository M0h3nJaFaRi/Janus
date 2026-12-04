using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.ChequeBooks.Events;

/// <summary>Raised when a cheque book is registered with its leaf range.</summary>
public sealed record ChequeBookCreatedEvent(
    Guid LedgerId,
    Guid ChequeBookId,
    int LeafCount,
    DateTimeOffset OccurredAtUtc) : DomainEvent(OccurredAtUtc);