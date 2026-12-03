using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Platform.Currencies;

/// <summary>LED-07 / M0 platform currency catalog.</summary>
public sealed record ListPlatformCurrenciesQuery : IQuery<IReadOnlyList<PlatformCurrencyDto>>, IAllowAnonymous;