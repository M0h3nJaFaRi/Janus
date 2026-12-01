using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Events;

/// <summary>
/// Raised when account metadata changes.
/// </summary>
public sealed record AccountEditedEvent(Guid LedgerId, Guid AccountId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);