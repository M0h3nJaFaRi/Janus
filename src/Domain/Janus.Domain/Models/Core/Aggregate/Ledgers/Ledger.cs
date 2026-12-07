using Common.Domain.Collections;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Events;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Common.Domain.Events;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers;

/// <summary>
/// Workspace / multi-ledger root aggregate (IDN-02). Not ledger-scoped itself.
/// </summary>
public sealed class Ledger : AggregateRoot<Guid>
{
    private readonly DomainCollection<LedgerMember> _members;

    /// <summary>
    /// Display name of the workspace.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// ISO 4217 code for the ledger functional currency (e.g. IRR).
    /// </summary>
    public string BaseCurrencyCode { get; private set; }

    /// <summary>
    /// Reserved encryption policy for future E2EE milestones.
    /// </summary>
    public EncryptionMode EncryptionMode { get; private set; }

    /// <summary>
    /// In-memory members of this aggregate (persisted as separate rows).
    /// </summary>
    public IReadOnlyList<LedgerMember> Members => _members;

    /// <summary>
    /// EF Core materialization only.
    /// </summary>
    private Ledger()
    {
        _members = new DomainCollection<LedgerMember>();
        Name = null!;
        BaseCurrencyCode = null!;
    }

    /// <summary>
    /// Creates a new ledger workspace.
    /// </summary>
    public static Ledger Create(
        Guid id,
        LedgerName name,
        string baseCurrencyCode = "IRR",
        ulong? createdBy = null,
        EncryptionMode encryptionMode = EncryptionMode.None,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrencyCode);

        var at = DomainEventTiming.Resolve(occurredAtUtc);

        var ledger = new Ledger(id, createdBy)
            .SetName(name)
            .SetBaseCurrencyCode(baseCurrencyCode)
            .SetEncryptionMode(encryptionMode);

        ledger.RaiseDomainEvent(new LedgerCreatedEvent(ledger.Id, at));
        return ledger;
    }

    /// <summary>
    /// Updates ledger display settings.
    /// </summary>
    public void UpdateSettings(
        LedgerName name,
        string baseCurrencyCode,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrencyCode);

        var incomingName = name.Value;
        var incomingCode = baseCurrencyCode.Trim().ToUpperInvariant();

        if (Name == incomingName && BaseCurrencyCode == incomingCode)
            return;

        SetName(name);
        SetBaseCurrencyCode(incomingCode);
        Touch(modifiedBy);

        RaiseDomainEvent(new LedgerEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the ledger and in-memory members.
    /// </summary>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        var at = DomainEventTiming.Resolve(occurredAtUtc);

        foreach (var member in _members)
        {
            member.Remove(deletedBy, at);
            foreach (var ev in member.CollectAndClearDomainEvents())
                RaiseDomainEvent(ev);
        }

        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerDeletedEvent(Id, at));
    }

    /// <summary>
    /// Adds a member to this ledger in the aggregate collection.
    /// </summary>
    public LedgerMember AddMember(
        Guid memberId,
        Guid userId,
        LedgerMemberRole role,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var member = LedgerMember.Create(memberId, Id, userId, role, createdBy, occurredAtUtc);
        _members.Add(member);

        foreach (var ev in member.CollectAndClearDomainEvents())
            RaiseDomainEvent(ev);

        return member;
    }

    internal Ledger SetName(LedgerName name)
    {
        Name = name.Value;
        return this;
    }

    internal Ledger SetBaseCurrencyCode(string baseCurrencyCode)
    {
        BaseCurrencyCode = baseCurrencyCode.Trim().ToUpperInvariant();
        return this;
    }

    internal Ledger SetEncryptionMode(EncryptionMode encryptionMode)
    {
        EncryptionMode = encryptionMode;
        return this;
    }

    private Ledger(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _members = new DomainCollection<LedgerMember>();
        Name = null!;
        BaseCurrencyCode = null!;
    }
}