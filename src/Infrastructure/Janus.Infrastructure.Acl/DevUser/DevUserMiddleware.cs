using System.Security.Claims;
using Janus.Infrastructure.Acl.Configuration.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Janus.Infrastructure.Acl.DevUser;

/// <summary>
/// Development-only user header that sets <see cref="ClaimsPrincipal"/> identity from <c>X-User-Id</c>.
/// Merges with the API-key principal so <c>ClaimTypes.NameIdentifier</c> is available alongside client claims.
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

        if (context.Request.Headers.TryGetValue(UserIdHeader, out var raw) &&
            Guid.TryParse(raw.ToString(), out var userId))
        {
            context.User = MergeUserIdClaim(context.User, userId);
        }

        await next(context).ConfigureAwait(false);
    }

    private static ClaimsPrincipal MergeUserIdClaim(ClaimsPrincipal current, Guid userId)
    {
        var existing = current.Identity as ClaimsIdentity;
        var claims = existing?.Claims.Where(c => c.Type != ClaimTypes.NameIdentifier).ToList()
                      ?? [];

        claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.ToString()));

        if (existing?.IsAuthenticated == true)
        {
            var identity = new ClaimsIdentity(
                claims,
                existing.AuthenticationType,
                existing.NameClaimType,
                existing.RoleClaimType);

            return new ClaimsPrincipal(identity);
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, AuthenticationType));
    }
}