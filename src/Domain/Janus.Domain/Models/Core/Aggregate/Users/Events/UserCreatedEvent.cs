using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Users.Events;

/// <summary>
/// Raised when a new platform user is registered.
/// </summary>
public sealed record UserCreatedEvent(Guid UserId, DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);