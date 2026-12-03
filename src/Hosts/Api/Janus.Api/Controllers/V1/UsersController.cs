using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.Users;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Users.GetCurrentUserProfile;
using Janus.Application.Contracts.Users.UpdateUserLocale;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>User profile and PLT-10 locale preference.</summary>
[ApiRoute("users/me")]
public sealed class UsersController(IQueryBus queries, ICommandBus commands) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> GetProfileAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetCurrentUserProfileQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPatch("locale")]
    public async Task<IActionResult> UpdateLocaleAsync(
        [FromBody] UpdateUserLocaleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new UpdateUserLocaleCommand(body.PreferredLocale, idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}