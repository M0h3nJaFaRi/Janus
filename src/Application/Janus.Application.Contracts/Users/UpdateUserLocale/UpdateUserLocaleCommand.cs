using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Users.UpdateUserLocale;

public sealed record UpdateUserLocaleCommand(
    string PreferredLocale,
    Guid IdempotencyId) : IIdempotentCommand<UserProfileDto>;