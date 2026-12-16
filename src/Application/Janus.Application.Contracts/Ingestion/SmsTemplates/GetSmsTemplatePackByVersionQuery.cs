using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ingestion.SmsTemplates;

/// <summary>Fetches a pack by semantic version label.</summary>
public sealed record GetSmsTemplatePackByVersionQuery(string VersionLabel, string? PackKey = null)
    : IQuery<SmsTemplatePackDto>, IAllowAnonymous;