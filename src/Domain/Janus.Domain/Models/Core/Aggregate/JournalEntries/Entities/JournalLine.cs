using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities.Events;

namespace Janus.Domain.Models.Core.Aggregate.JournalEntries.Entities;

/// <summary>
/// One leg of a double-entry journal entry (LED-08). Debits are positive signed amounts.
/// </summary>
public sealed class JournalLine : Entity<Guid>, ILedgerScoped
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Pending domain events raised by this entity.
    /// </summary>
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Ledger tenant key (denormalized for filters).
    /// </summary>
    public Guid LedgerId { get; private set; }

    /// <summary>
    /// Parent journal entry identifier.
    /// </summary>
    public Guid JournalEntryId { get; private set; }

    /// <summary>
    /// Account this line posts to.
    /// </summary>
    public ulong AccountId { get; private set; }

    /// <summary>
    /// Signed amount in <see cref="CurrencyCode"/> (debit positive).
    /// </summary>
    public decimal SignedAmount { get; private set; }

    /// <summary>
    /// ISO 4217 code for <see cref="SignedAmount"/>.
    /// </summary>
    public string CurrencyCode { get; private set; }

    /// <summary>
    /// Amount expressed in ledger base currency when FX applies.
    /// </summary>
    public decimal? FunctionalAmount { get; private set; }

    /// <summary>
    /// Applied exchange rate when line currency differs from account functional currency.
    /// </summary>
    public decimal? ExchangeRate { get; private set; }

    /// <summary>
    /// Optional line memo.
    /// </summary>
    public string? Memo { get; private set; }

    private JournalLine()
    {
        CurrencyCode = null!;
    }

    /// <summary>
    /// Creates a journal line for a draft entry.
    /// </summary>
    public static JournalLine Create(
        Guid id,
        Guid ledgerId,
        Guid journalEntryId,
        ulong accountId,
        decimal signedAmount,
        string currencyCode,
        decimal? functionalAmount = null,
        decimal? exchangeRate = null,
        string? memo = null,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);
        if (signedAmount == 0m)
            throw new ArgumentException("Journal line amount cannot be zero.", nameof(signedAmount));

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var line = new JournalLine(id, createdBy)
        {
            LedgerId = ledgerId,
            JournalEntryId = journalEntryId,
            AccountId = accountId,
            SignedAmount = signedAmount,
            CurrencyCode = currencyCode.Trim().ToUpperInvariant(),
            FunctionalAmount = functionalAmount,
            ExchangeRate = exchangeRate,
            Memo = string.IsNullOrWhiteSpace(memo) ? null : memo.Trim(),
        };

        EntityDomainEventSupport.Raise(
            line._domainEvents,
            new JournalLineCreatedEvent(ledgerId, journalEntryId, line.Id, at));

        return line;
    }

    /// <summary>
    /// Creates a negated copy for reversal posting (new identity, same economic data inverted).
    /// </summary>
    internal static JournalLine CreateReversalLine(
        Guid id,
        JournalLine source,
        Guid reversalEntryId,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentNullException.ThrowIfNull(source);

        return Create(
            id,
            source.LedgerId,
            reversalEntryId,
            source.AccountId,
            -source.SignedAmount,
            source.CurrencyCode,
            source.FunctionalAmount is null ? null : -source.FunctionalAmount,
            source.ExchangeRate,
            source.Memo,
            createdBy,
            occurredAtUtc);
    }

    /// <summary>
    /// Soft-deletes this line (draft entries only; caller enforces immutability).
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        EntityDomainEventSupport.Raise(
            _domainEvents,
            new JournalLineDeletedEvent(LedgerId, JournalEntryId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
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

    private JournalLine(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        CurrencyCode = null!;
    }
}