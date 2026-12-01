using Microsoft.Extensions.Options;
using Janus.Infrastructure.Redis.Configuration.Options;

namespace Janus.Infrastructure.Redis.Configuration.Validators;

/// <summary>
/// Validates <see cref="JanusRedisOptions"/> at options bind / host start.
/// </summary>
internal sealed class JanusRedisOptionsValidator : IValidateOptions<JanusRedisOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, JanusRedisOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Host))
            failures.Add($"{JanusRedisOptions.SectionName}:Host is required.");

        if (options.Port <= 0)
            failures.Add($"{JanusRedisOptions.SectionName}:Port must be greater than zero.");

        if (string.IsNullOrWhiteSpace(options.HostRole))
            failures.Add($"{JanusRedisOptions.SectionName}:HostRole is required.");

        if (options.Connection.ConnectRetry < 0)
            failures.Add($"{JanusRedisOptions.SectionName}:Connection:ConnectRetry must be zero or greater.");

        if (options.Connection.AsyncTimeout <= TimeSpan.Zero || options.Connection.ConnectTimeout <= TimeSpan.Zero || 
            options.Connection.SyncTimeout <= TimeSpan.Zero || options.Connection.KeepAlive <= TimeSpan.Zero)
            failures.Add($"{JanusRedisOptions.SectionName}:Connection timeouts and KeepAlive must be greater than zero.");

        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:Cache:Database", options.Cache.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:Idempotency:Database", options.Idempotency.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:RateLimit:Database", options.RateLimit.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:Token:Database", options.Token.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:Lock:Database", options.Lock.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:EventStore:Database", options.EventStore.Database);
        ValidateDatabase(failures, $"{JanusRedisOptions.SectionName}:Queue:Database", options.Queue.Database);

        if (string.IsNullOrWhiteSpace(options.EventStore.DefaultStream))
            failures.Add($"{JanusRedisOptions.SectionName}:EventStore:DefaultStream is required.");

        if (options.EventStore.MaxStreamLength < 0)
            failures.Add($"{JanusRedisOptions.SectionName}:EventStore:MaxStreamLength must be zero or greater.");

        if (options.Queue.MaxStreamLength < 0)
            failures.Add($"{JanusRedisOptions.SectionName}:Queue:MaxStreamLength must be zero or greater.");

        return failures.Count > 0 ? ValidateOptionsResult.Fail(failures) : ValidateOptionsResult.Success;
    }

    private static void ValidateDatabase(List<string> failures, string path, uint database)
    {
        if (database < 0) failures.Add($"{path} must be zero or greater.");
    }
}