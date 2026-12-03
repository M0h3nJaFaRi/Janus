namespace Janus.Api.Extensions;

/// <summary>
/// Reads the <c>Idempotency-Key</c> header for mutating endpoints.
/// </summary>
public static class IdempotencyKeyExtensions
{
    public const string HeaderName = "Idempotency-Key";

    public static Guid RequireIdempotencyId(this HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderName, out var values) || string.IsNullOrWhiteSpace(values))
            throw new BadHttpRequestException($"Missing required header '{HeaderName}'.");

        var raw = values.ToString().Trim();
        if (!Guid.TryParse(raw, out var id) || id == Guid.Empty)
            throw new BadHttpRequestException($"'{HeaderName}' must be a non-empty GUID.");

        return id;
    }
}