using Janus.Application.Contracts.Client.Enums;

namespace Janus.Application.Contracts.Client.Settings;

public sealed record UserClientSettingsDto(
    Guid UserId,
    AppLockModeApi AppLockMode,
    bool HideAmountsEnabled,
    string PreferredLocale);