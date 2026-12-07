using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Associates a tag with a ledger transaction (LED-05).
/// </summary>
public sealed class LedgerTransactionTagLink : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Pending domain events raised by this entity.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private LedgerTransactionTagLink() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent ledger transaction.</summary>
    public Guid LedgerTransactionId { get; private set; }

    /// <summary>Linked tag.</summary>
    public Guid TagId { get; private set; }

    /// <summary>
    /// Creates a tag link row.
    /// </summary>
    public static LedgerTransactionTagLink Create(
        Guid id,
        Guid ledgerId,
        Guid ledgerTransactionId,
        Guid tagId,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var link = new LedgerTransactionTagLink(id, createdBy)
        {
            LedgerId = ledgerId,
            LedgerTransactionId = ledgerTransactionId,
            TagId = tagId,
        };

        EntityDomainEventSupport.Raise(
            link._domainEvents,
            new LedgerTransactionTagLinkCreatedEvent(ledgerId, ledgerTransactionId, link.Id, at));

        return link;
    }

    /// <summary>
    /// Soft-deletes this tag link.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerTransactionTagLinkDeletedEvent(LedgerId, LedgerTransactionId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private LedgerTransactionTagLink(Guid id, ulong? createdBy) : base(id, createdBy) { }
}