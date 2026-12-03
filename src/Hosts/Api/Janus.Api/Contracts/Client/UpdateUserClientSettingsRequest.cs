using Janus.Application.Contracts.Client.Enums;

namespace Janus.Api.Contracts.Client;

public sealed record UpdateUserClientSettingsRequest(
    AppLockModeApi AppLockMode,
    bool HideAmountsEnabled);