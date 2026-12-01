using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Events;

/// <summary>
/// Raised when an account is soft-deleted.
/// </summary>
public sealed record AccountDeletedEvent(Guid LedgerId, Guid AccountId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);