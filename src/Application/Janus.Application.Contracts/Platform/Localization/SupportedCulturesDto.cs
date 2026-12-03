namespace Janus.Application.Contracts.Platform.Localization;

public sealed record SupportedCulturesDto(
    IReadOnlyList<CultureOptionDto> Cultures);

public sealed record CultureOptionDto(string Code, string NativeName, bool Rtl);