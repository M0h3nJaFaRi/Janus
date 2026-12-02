using System.Collections.Concurrent;
using Common.Application.Idempotency;

namespace Janus.Infrastructure.Idempotency;

/// <summary>
/// Process-local idempotency store for development or tests when Redis is unavailable.
/// </summary>
public sealed class MemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, object> _cache = new(StringComparer.Ordinal);

    public Task<(bool Found, TResponse? Response)> TryGetAsync<TResponse>(string key, CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(key, out var boxed) && boxed is TResponse response)
            return Task.FromResult<(bool, TResponse?)>((true, response));

        return Task.FromResult<(bool, TResponse?)>((false, default));
    }

    public Task SetAsync<TResponse>(string key, TResponse response, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        _ = ttl;
        _cache[key] = response!;
        return Task.CompletedTask;
    }
}