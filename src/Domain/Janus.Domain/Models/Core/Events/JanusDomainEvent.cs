using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Events;

/// <summary>
/// Janus domain event with an explicit UTC occurrence time (Common <see cref="DomainEvent"/> stamps at construction only).
/// </summary>
public abstract record JanusDomainEvent(DateTimeOffset OccurredAtUtc, uint SchemaVersion = 1) : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTimeOffset OccurredOnUtc => OccurredAtUtc;
}