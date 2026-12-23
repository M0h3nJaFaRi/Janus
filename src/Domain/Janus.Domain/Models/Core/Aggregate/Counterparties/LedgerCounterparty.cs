using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Counterparties.Events;

namespace Janus.Domain.Models.Core.Aggregate.Counterparties;

/// <summary>Person or organization tracked for interpersonal loans within a ledger (CPT-01).</summary>
public sealed class LedgerCounterparty : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerCounterparty() { }

    /// <summary>Ledger scope.</summary>
    public Guid LedgerId { get; private set; }

    /// <summary>Display name shown in UI and reports.</summary>
    public string DisplayName { get; private set; } = null!;

    /// <summary>Creates a counterparty row.</summary>
    public static LedgerCounterparty Create(
        Guid id,
        Guid ledgerId,
        string displayName,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new LedgerCounterparty(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetDisplayName(displayName.Trim());

        row.RaiseDomainEvent(new LedgerCounterpartyCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    /// <summary>Renames the counterparty.</summary>
    public void Rename(string displayName, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        var trimmed = displayName.Trim();
        if (string.Equals(DisplayName, trimmed, StringComparison.Ordinal))
            return;

        SetDisplayName(trimmed);
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerCounterpartyEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>Soft-deletes the counterparty.</summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerCounterpartyDeletedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal LedgerCounterparty SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerCounterparty SetDisplayName(string displayName)
    {
        DisplayName = displayName;
        return this;
    }

    private LedgerCounterparty(Guid id, ulong? createdBy) : base(id, createdBy) { }
}