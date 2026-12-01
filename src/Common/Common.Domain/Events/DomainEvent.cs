namespace Common.Domain.Events;

/// <summary>
/// Base domain event with an explicit UTC occurrence time and schema version.
/// </summary>
public abstract record DomainEvent(DateTimeOffset OccurredAtUtc, uint SchemaVersion = 1) : IDomainEvent
{
    /// <inheritdoc />
    public Guid EventId { get; } = Guid.NewGuid();

    /// <inheritdoc />
    public DateTimeOffset OccurredOnUtc => OccurredAtUtc;
}