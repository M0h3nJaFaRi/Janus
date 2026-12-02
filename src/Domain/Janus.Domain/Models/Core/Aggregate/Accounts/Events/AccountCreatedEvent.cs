using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Accounts.Events;

/// <summary>
/// Raised when a chart account is created.
/// </summary>
public sealed record AccountCreatedEvent(Guid LedgerId, ulong AccountId, DateTimeOffset OccurredAtUtc)
    : DomainEvent(OccurredAtUtc);