using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Events;

/// <summary>
/// Collects domain events for entities that are not aggregate roots (Reggie <see cref="Common.Domain.Core.Entity{TId}"/> has no event list).
/// </summary>
public static class EntityDomainEventSupport
{
    /// <summary>
    /// Appends an event to the entity's pending list.
    /// </summary>
    public static void Raise(List<IDomainEvent> events, IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        events.Add(domainEvent);
    }

    /// <summary>
    /// Clears and returns pending entity events for dispatch after commit.
    /// </summary>
    public static IReadOnlyCollection<IDomainEvent> Dequeue(List<IDomainEvent> events)
    {
        if (events.Count == 0)
            return Array.Empty<IDomainEvent>();

        var copy = events.ToArray();
        events.Clear();
        return copy;
    }
}