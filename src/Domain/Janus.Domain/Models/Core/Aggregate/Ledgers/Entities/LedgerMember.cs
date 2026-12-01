using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;

/// <summary>
/// Membership and role within a ledger (IDN-03).
/// </summary>
public sealed class LedgerMember : Entity<Guid>, ILedgerScoped
{
    public Guid LedgerId { get; private set; }

    public Guid UserId { get; private set; }

    public LedgerMemberRole Role { get; private set; }

    private LedgerMember() { }

    internal static LedgerMember Create(
        Guid id,
        Guid ledgerId,
        Guid userId,
        LedgerMemberRole role,
        ulong? createdBy = null)
    {
        return new LedgerMember(id, createdBy)
        {
            LedgerId = ledgerId,
            UserId = userId,
            Role = role,
        };
    }

    private LedgerMember(Guid id, ulong? createdBy) : base(id, createdBy) { }
}