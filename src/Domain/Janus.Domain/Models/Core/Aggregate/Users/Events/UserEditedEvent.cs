using Janus.Domain.Models.Core.Events;

namespace Janus.Domain.Models.Core.Aggregate.Users.Events;

/// <summary>
/// Raised when user profile fields are updated.
/// </summary>
public sealed record UserEditedEvent(Guid UserId, DateTimeOffset OccurredAtUtc)
    : JanusDomainEvent(OccurredAtUtc);