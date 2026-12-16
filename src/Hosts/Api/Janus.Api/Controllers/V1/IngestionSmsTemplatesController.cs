using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Ingestion.SmsTemplates;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>ING-02 SMS template pack delivery (client-side parsing).</summary>
[ApiRoute("ingestion/sms-template-packs")]
public sealed class IngestionSmsTemplatesController(IQueryBus queries) : ControllerV1
{
    [HttpGet("latest")]
    public async Task<IActionResult> GetLatestAsync(
        [FromQuery] string? packKey,
        CancellationToken cancellationToken)
    {
        var result = await queries
            .SendAsync(new GetLatestSmsTemplatePackQuery(packKey), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{versionLabel}")]
    public async Task<IActionResult> GetByVersionAsync(
        [FromRoute] string versionLabel,
        [FromQuery] string? packKey,
        CancellationToken cancellationToken)
    {
        var result = await queries
            .SendAsync(new GetSmsTemplatePackByVersionQuery(versionLabel, packKey), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }
}