namespace Janus.Api.Extensions;

/// <summary>
/// Reads the <c>Idempotency-Key</c> header for mutating endpoints.
/// </summary>
public static class IdempotencyKeyExtensions
{
    public const string HeaderName = "Idempotency-Key";

    public static string RequireIdempotencyKey(this HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderName, out var values) || string.IsNullOrWhiteSpace(values))
            throw new BadHttpRequestException($"Missing required header '{HeaderName}'.");

        return values.ToString().Trim();
    }
}