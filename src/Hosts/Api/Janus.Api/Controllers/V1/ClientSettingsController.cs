using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.Client;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Client.Settings;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>CLT-01/02 client contract (no secrets).</summary>
[ApiRoute("client")]
public sealed class ClientSettingsController(IQueryBus queries, ICommandBus commands) : ControllerV1
{
    [HttpGet("settings/schema")]
    public async Task<IActionResult> SchemaAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetClientSettingsSchemaQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("settings/me")]
    public async Task<IActionResult> GetMineAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetUserClientSettingsQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("settings/me")]
    public async Task<IActionResult> UpdateMineAsync(
        [FromBody] UpdateUserClientSettingsRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateUserClientSettingsCommand(body.AppLockMode, body.HideAmountsEnabled, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}