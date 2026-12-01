using Common.Domain.Collections;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Events;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;
using Janus.Domain.Models.Core.Events;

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
    /// <param name="id">Ledger identifier.</param>
    /// <param name="name">Validated display name.</param>
    /// <param name="baseCurrencyCode">ISO 4217 currency code; defaults to IRR when omitted.</param>
    /// <param name="createdBy">Actor snowflake id when known.</param>
    /// <param name="encryptionMode">Encryption policy; only <see cref="EncryptionMode.None"/> in M0.</param>
    /// <param name="occurredAtUtc">UTC time for the created event; defaults to now when omitted.</param>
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
        {
            Name = name.Value,
            BaseCurrencyCode = baseCurrencyCode.Trim().ToUpperInvariant(),
            EncryptionMode = encryptionMode,
        };

        ledger.RaiseDomainEvent(new LedgerCreatedEvent(ledger.Id, at));
        return ledger;
    }

    /// <summary>
    /// Updates ledger display settings.
    /// </summary>
    /// <param name="name">New name.</param>
    /// <param name="baseCurrencyCode">New ISO currency code.</param>
    /// <param name="modifiedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the edited event.</param>
    public void UpdateSettings(
        LedgerName name,
        string baseCurrencyCode,
        ulong? modifiedBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrencyCode);

        Name = name.Value;
        BaseCurrencyCode = baseCurrencyCode.Trim().ToUpperInvariant();
        Touch(modifiedBy);

        RaiseDomainEvent(new LedgerEditedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Soft-deletes the ledger.
    /// </summary>
    /// <param name="deletedBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the deleted event.</param>
    public void Delete(ulong? deletedBy = null, DateTimeOffset occurredAtUtc = default)
    {
        MarkAsRemoved(deletedBy);
        RaiseDomainEvent(new LedgerDeletedEvent(Id, DomainEventTiming.Resolve(occurredAtUtc)));
    }

    /// <summary>
    /// Adds a member to this ledger in the aggregate collection.
    /// </summary>
    /// <param name="memberId">New membership row id.</param>
    /// <param name="userId">User to add.</param>
    /// <param name="role">Role to grant.</param>
    /// <param name="createdBy">Actor snowflake id when known.</param>
    /// <param name="occurredAtUtc">UTC time for the member created event.</param>
    /// <returns>The created <see cref="LedgerMember"/>.</returns>
    public LedgerMember AddMember(
        Guid memberId,
        Guid userId,
        LedgerMemberRole role,
        ulong? createdBy = null,
        DateTimeOffset occurredAtUtc = default)
    {
        var member = LedgerMember.Create(memberId, Id, userId, role, createdBy, occurredAtUtc);
        _members.Add(member);
        return member;
    }

    private Ledger(Guid id, ulong? createdBy) : base(id, createdBy)
    {
        _members = new DomainCollection<LedgerMember>();
        Name = null!;
        BaseCurrencyCode = null!;
    }
}