using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Users.Events;

/// <summary>
/// Raised when a user is soft-deleted.
/// </summary>
public sealed record UserDeletedEvent(Guid UserId, DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);