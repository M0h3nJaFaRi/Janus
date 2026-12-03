using Common.Application;
using Common.Application.Authorization;
using Common.Application.Authorization.Abstraction;
using Janus.Application.Authorization;
using Janus.Application.Ingestion;
using Janus.Application.LedgerTransactions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace Janus.Application;

/// <summary>
/// Registers Janus application services and the shared CQRS pipeline.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers Janus command/query handlers and calls <see cref="Common.Application.DependencyInjection.AddCommonApplication"/>.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCommonApplication(typeof(AssemblyMarker).Assembly);

        services.AddScoped<LedgerImportRowParser>();
        services.AddScoped<MonthLockPostingGuard>();
        services.AddScoped<Reporting.LedgerFullExportComposer>();

        services.RemoveAll<IAuthorizationService>();
        services.RemoveAll<IPermissionProvider>();
        services.AddScoped<IPermissionProvider, NullPermissionProvider>();
        services.AddScoped<IAuthorizationService, DefaultAuthorizationService>();

        RegisterAuthorizationPolicies(services, typeof(AssemblyMarker).Assembly);

        return services;
    }

    private static void RegisterAuthorizationPolicies(IServiceCollection services, Assembly assembly)
    {
        foreach (var type in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
        {
            foreach (var iface in type.GetInterfaces())
            {
                if (iface.IsGenericType && iface.GetGenericTypeDefinition() == typeof(IAuthorizationPolicy<>))
                    services.TryAddScoped(iface, type);
            }
        }
    }
}