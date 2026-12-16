using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;

namespace Janus.Application.Contracts.Ingestion.SmsTemplates;

/// <summary>Returns the newest published pack for the default catalog key.</summary>
public sealed record GetLatestSmsTemplatePackQuery(string? PackKey = null)
    : IQuery<SmsTemplatePackDto>, IAllowAnonymous;