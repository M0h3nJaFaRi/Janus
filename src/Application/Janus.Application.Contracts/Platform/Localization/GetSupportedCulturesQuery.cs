using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Platform.Localization;

/// <summary>PLT-10 supported UI cultures.</summary>
public sealed record GetSupportedCulturesQuery : IQuery<SupportedCulturesDto>, IAllowAnonymous;