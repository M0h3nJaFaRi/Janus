using System.Security.Claims;
using Janus.Infrastructure.Acl.Configuration.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Janus.Infrastructure.Acl.DevUser;

/// <summary>
/// Development-only user header that sets <see cref="ClaimsPrincipal"/> identity from <c>X-User-Id</c>.
/// </summary>
public sealed class DevUserMiddleware(IOptionsMonitor<AclOptions> options) : IMiddleware
{
    public const string AuthenticationType = "DevUser";
    public const string UserIdHeader = "X-User-Id";

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (!options.CurrentValue.DevAuthEnabled)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            await next(context).ConfigureAwait(false);
            return;
        }

        if (context.Request.Headers.TryGetValue(UserIdHeader, out var raw) &&
            Guid.TryParse(raw.ToString(), out var userId))
        {
            context.User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, userId.ToString())],
                AuthenticationType));
        }

        await next(context).ConfigureAwait(false);
    }
}