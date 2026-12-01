namespace Janus.Domain.Models.Core.Events;

/// <summary>
/// Normalizes occurrence timestamps for domain events when no <c>IClock</c> is available in Domain yet.
/// </summary>
public static class DomainEventTiming
{
    /// <summary>
    /// Uses <paramref name="occurredAtUtc"/> when set; otherwise <see cref="DateTimeOffset.UtcNow"/>.
    /// </summary>
    public static DateTimeOffset Resolve(DateTimeOffset occurredAtUtc) =>
        occurredAtUtc == default ? DateTimeOffset.UtcNow : occurredAtUtc;
}