using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Events;

/// <summary>
/// Raised when an account is soft-deleted.
/// </summary>
public sealed record AccountDeletedEvent(Guid LedgerId, ulong AccountId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);