using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities.Events;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;

/// <summary>
/// Membership link between a platform user and a ledger with an authorization role (IDN-03).
/// </summary>
public sealed class LedgerMember : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Pending domain events raised by this entity.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Ledger this membership belongs to.
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Platform user that is a member.
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// Effective role for authorization within the ledger.
    /// </summary>
    public LedgerMemberRole Role { get; private set; }

    private LedgerMember() { }

    /// <summary>
    /// Creates a new ledger membership row.
    /// </summary>
    public static LedgerMember Create(
        Guid id,
        Guid ledgerId,
        Guid userId,
        LedgerMemberRole role,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var member = new LedgerMember(id, createdBy)
        {
            LedgerId = ledgerId,
            UserId = userId,
            Role = role,
        };

        EntityDomainEventSupport.Raise(
            member._domainEvents,
            new LedgerMemberCreatedEvent(ledgerId, member.Id, at));

        return member;
    }

    /// <summary>
    /// Changes the member's role.
    /// </summary>
    /// <param name="role">New role.</param>
    /// <param name="modifiedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the edited event.</param>
    public void ChangeRole(LedgerMemberRole role, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        Role = role;
        Touch(modifiedBy);

        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerMemberEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes this membership.
    /// </summary>
    /// <param name="deletedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the deleted event.</param>
    public void Remove(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);

        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerMemberDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Returns and clears pending domain events for promotion to the aggregate root.
    /// </summary>
    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private LedgerMember(Guid id, ulong? createdBy) : base(id, createdBy) { }
}