using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Contracts.Users;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Users.RegisterUser;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>Platform user registration (IDN-01).</summary>
[ApiRoute("users")]
public sealed class UserRegistrationController(ICommandBus commands) : ControllerV1
{
    /// <summary>Creates a new user. Requires API key; no session. Use returned <c>id</c> as <c>X-User-Id</c> in Development.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync(
        [FromBody] RegisterUserRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RegisterUserCommand(body.DisplayName, body.Email, body.Phone, body.PreferredLocale, idempotencyId),
            cancellationToken).ConfigureAwait(false);

        return CreatedResponse(result);
    }
}