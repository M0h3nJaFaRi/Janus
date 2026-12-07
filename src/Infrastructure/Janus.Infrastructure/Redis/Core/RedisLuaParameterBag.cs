namespace Janus.Infrastructure.Redis.Core;

/// <summary>
/// Strongly-typed Lua script parameters for StackExchange.Redis (ExpandoObject is not supported).
/// Property names match <c>@name</c> tokens in <see cref="Core.Scripts.RedisScripts"/>.
/// </summary>
internal sealed class RedisLuaParameterBag
{
    public string? key { get; set; }

    public long? now { get; set; }

    public long? window { get; set; }

    public int? limit { get; set; }

    public string? member { get; set; }

    public string? token { get; set; }
}