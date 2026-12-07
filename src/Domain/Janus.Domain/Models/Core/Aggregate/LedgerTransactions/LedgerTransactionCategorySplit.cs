using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Events;

namespace Janus.Domain.Models.Core.Aggregate.LedgerTransactions;

/// <summary>
/// Category allocation line for a ledger transaction (LED-06).
/// </summary>
public sealed class LedgerTransactionCategorySplit : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Pending domain events raised by this entity.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    private LedgerTransactionCategorySplit() { }

    /// <inheritdoc />
    public Guid LedgerId { get; private set; }

    /// <summary>Parent ledger transaction.</summary>
    public Guid LedgerTransactionId { get; private set; }

    /// <summary>Classifying category.</summary>
    public Guid CategoryId { get; private set; }

    /// <summary>Positive amount in transaction <see cref="LedgerTransaction.CurrencyCode"/>.</summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Creates a category split row.
    /// </summary>
    public static LedgerTransactionCategorySplit Create(
        Guid id,
        Guid ledgerId,
        Guid ledgerTransactionId,
        Guid categoryId,
        decimal amount,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        if (amount <= 0m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var split = new LedgerTransactionCategorySplit(id, createdBy)
        {
            LedgerId = ledgerId,
            LedgerTransactionId = ledgerTransactionId,
            CategoryId = categoryId,
            Amount = amount,
        };

        EntityDomainEventSupport.Raise(
            split._domainEvents,
            new LedgerTransactionCategorySplitCreatedEvent(ledgerId, ledgerTransactionId, split.Id, at));

        return split;
    }

    /// <summary>
    /// Soft-deletes this split.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new LedgerTransactionCategorySplitDeletedEvent(LedgerId, LedgerTransactionId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal IReadOnlyList<IDomainEvent> CollectAndClearDomainEvents()
    {
        var copy = _domainEvents.ToArray();
        _domainEvents.Clear();
        return copy;
    }

    private LedgerTransactionCategorySplit(Guid id, ulong? createdBy) : base(id, createdBy) { }
}