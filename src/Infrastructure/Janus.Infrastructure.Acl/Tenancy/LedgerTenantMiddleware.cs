using Janus.Application.Contracts.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Janus.Infrastructure.Acl.Tenancy;

/// <summary>
/// Sets EF tenant scope from route <c>ledgerId</c> when present.
/// </summary>
public sealed class LedgerTenantMiddleware : IMiddleware
{
    public Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var tenant = context.RequestServices.GetService<IScopedLedgerTenantContext>();
        if (tenant is not null &&
            context.Request.RouteValues.TryGetValue("ledgerId", out var raw) &&
            Guid.TryParse(raw?.ToString(), out var ledgerId))
        {
            tenant.LedgerId = ledgerId;
        }

        return next(context);
    }
}