using Common.Domain.Core;
using Common.Domain.Events;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Payees.Events;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.Models.Core.Aggregate.Payees;

/// <summary>Canonical payee name within a ledger (LED-14).</summary>
public sealed class LedgerPayee : AggregateRoot<Guid>, ILedgerScoped
{
    private LedgerPayee() { }

    public Guid LedgerId { get; private set; }

    public string DisplayName { get; private set; } = null!;

    public string NormalizedKey { get; private set; } = null!;

    public static LedgerPayee Create(
        Guid id,
        Guid ledgerId,
        string displayName,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var row = new LedgerPayee(id, createdBy)
            .SetLedgerId(ledgerId)
            .SetDisplayName(displayName.Trim())
            .SetNormalizedKey(PayeeTextNormalizer.Normalize(displayName));

        row.RaiseDomainEvent(new LedgerPayeeCreatedEvent(ledgerId, row.Id, at));
        return row;
    }

    public void Rename(string displayName, ulong? modifiedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        var trimmed = displayName.Trim();
        if (string.Equals(DisplayName, trimmed, StringComparison.Ordinal))
            return;

        SetDisplayName(trimmed);
        SetNormalizedKey(PayeeTextNormalizer.Normalize(trimmed));
        Touch(modifiedBy);
        RaiseDomainEvent(new LedgerPayeeEditedEvent(LedgerId, Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    internal LedgerPayee SetLedgerId(Guid ledgerId)
    {
        LedgerId = ledgerId;
        return this;
    }

    internal LedgerPayee SetDisplayName(string displayName)
    {
        DisplayName = displayName;
        return this;
    }

    internal LedgerPayee SetNormalizedKey(string normalizedKey)
    {
        NormalizedKey = normalizedKey;
        return this;
    }

    private LedgerPayee(Guid id, ulong? createdBy) : base(id, createdBy) { }
}