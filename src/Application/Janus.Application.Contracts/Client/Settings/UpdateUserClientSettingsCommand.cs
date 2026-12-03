using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Client.Enums;

namespace Janus.Application.Contracts.Client.Settings;

public sealed record UpdateUserClientSettingsCommand(
    AppLockModeApi AppLockMode,
    bool HideAmountsEnabled,
    Guid IdempotencyId) : IIdempotentCommand<UserClientSettingsDto>;