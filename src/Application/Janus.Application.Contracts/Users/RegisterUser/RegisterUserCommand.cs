using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Users;

namespace Janus.Application.Contracts.Users.RegisterUser;

/// <summary>
/// Creates a platform user (IDN-01 dev/local registration).
/// </summary>
public sealed record RegisterUserCommand(
    string DisplayName,
    string? Email,
    string? Phone,
    string PreferredLocale,
    Guid IdempotencyId) : IIdempotentCommand<UserProfileDto>, IAllowAnonymous;