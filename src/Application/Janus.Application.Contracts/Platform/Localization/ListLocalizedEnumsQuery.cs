using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Platform.Localization;

/// <summary>PLT-10 enum display strings for API clients.</summary>
public sealed record ListLocalizedEnumsQuery(
    IReadOnlyList<string> TypeNames,
    string? Locale) : IQuery<LocalizedEnumCatalogDto>, IAllowAnonymous;