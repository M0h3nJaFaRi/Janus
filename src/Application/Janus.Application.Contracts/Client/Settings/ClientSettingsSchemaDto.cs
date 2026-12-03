using Janus.Application.Contracts.Client.Enums;

namespace Janus.Application.Contracts.Client.Settings;

/// <summary>CLT-01/02 contract metadata for mobile/web clients.</summary>
public sealed record ClientSettingsSchemaDto(
    string ContractVersion,
    IReadOnlyList<AppLockModeOptionDto> AppLockModes,
    bool HideAmountsSupported);

public sealed record AppLockModeOptionDto(
    AppLockModeApi Value,
    string LabelFa,
    string LabelEn);