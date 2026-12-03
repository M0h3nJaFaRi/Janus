using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Client.Settings;

/// <summary>CLT-01/02 stable OpenAPI contract shape.</summary>
public sealed record GetClientSettingsSchemaQuery : IQuery<ClientSettingsSchemaDto>, IAllowAnonymous;