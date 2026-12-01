using Common.Application.Caching;
using Common.Application.Events;
using Common.Application.Idempotency;
using Common.Application.Locking;
using Common.Application.Queuing;
using Common.Application.RateLimiting;
using Common.Application.Tokens;
using Janus.Infrastructure.Redis.Adapters.Caching;
using Janus.Infrastructure.Redis.Adapters.Events;
using Janus.Infrastructure.Redis.Adapters.Idempotency;
using Janus.Infrastructure.Redis.Adapters.Locking;
using Janus.Infrastructure.Redis.Adapters.Queuing;
using Janus.Infrastructure.Redis.Adapters.RateLimiting;
using Janus.Infrastructure.Redis.Adapters.Tokens;
using Janus.Infrastructure.Redis.Configuration.Options;
using Janus.Infrastructure.Redis.Configuration.Validators;
using Janus.Infrastructure.Redis.Core;
using Janus.Infrastructure.Redis.Observability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace Janus.Infrastructure.Redis;

/// <summary>
/// Internal Redis registration for Janus infrastructure.
/// </summary>
internal static class RedisServiceCollectionExtensions
{
    /// <summary>
    /// Registers Redis core and distributed CQRS adapters.
    /// </summary>
    internal static IServiceCollection AddJanusRedis(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.TryAddSingleton<IValidateOptions<JanusRedisOptions>, JanusRedisOptionsValidator>();

        services.AddOptions<JanusRedisOptions>().Bind(configuration.GetSection(JanusRedisOptions.SectionName)).ValidateOnStart();

        services.AddSingleton<RedisCore>();
        services.AddSingleton<RedisMetrics>();
        services.AddSingleton<IRedisCore, RedisInstrumentedCore>();
        services.AddSingleton<IRequestCache, RedisRequestCache>();
        services.AddSingleton<IIdempotencyStore, RedisIdempotencyStore>();
        services.AddSingleton<IRedisRateLimiter, RedisRateLimiter>();
        services.AddSingleton<IRedisTokenStore, RedisTokenStore>();
        services.AddSingleton<IRedisDistributedLock, RedisDistributedLock>();
        services.AddSingleton<IRedisEventStore, RedisEventStore>();
        services.AddSingleton<IRedisQueue, RedisQueue>();

        return services;
    }
}
