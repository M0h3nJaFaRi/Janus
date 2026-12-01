using Common.Domain.Collections;
using Common.Domain.Core;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.ValueObjects;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers;

/// <summary>
/// Workspace / multi-ledger root (IDN-02). Not ledger-scoped itself.
/// </summary>
public sealed class Ledger : AggregateRoot<Guid>
{
    private readonly DomainCollection<LedgerMember> _members = new();

    public string Name { get; private set; } = string.Empty;

    public string BaseCurrencyCode { get; private set; } = "IRR";

    public EncryptionMode EncryptionMode { get; private set; } = EncryptionMode.None;

    public IReadOnlyList<LedgerMember> Members => _members;

    private Ledger() { }

    public static Ledger Create(
        Guid id,
        LedgerName name,
        string baseCurrencyCode,
        ulong? createdBy = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseCurrencyCode);

        return new Ledger(id, createdBy)
        {
            Name = name.Value,
            BaseCurrencyCode = baseCurrencyCode.Trim().ToUpperInvariant(),
            EncryptionMode = EncryptionMode.None,
        };
    }

    public LedgerMember AddMember(Guid memberId, Guid userId, LedgerMemberRole role, ulong? createdBy = null)
    {
        var member = LedgerMember.Create(memberId, Id, userId, role, createdBy);
        _members.Add(member);
        return member;
    }

    private Ledger(Guid id, ulong? createdBy) : base(id, createdBy) { }
}