using Common.Application;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        return services;
    }
}