namespace Janus.Application.Contracts.Platform.Localization;

public sealed record LocalizedEnumCatalogDto(
    IReadOnlyList<LocalizedEnumTypeDto> Types);

public sealed record LocalizedEnumTypeDto(
    string TypeName,
    IReadOnlyList<LocalizedEnumMemberDto> Members);

public sealed record LocalizedEnumMemberDto(
    string Name,
    string Value,
    string Label);