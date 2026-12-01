using Common.Domain.Core;
using Janus.Domain.Models.Core.Abstractions;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Entities;

/// <summary>
/// Membership link between a platform user and a ledger with an authorization role (IDN-03).
/// </summary>
public sealed class LedgerMember : Entity<Guid>, ILedgerScoped
{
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
    /// <param name="id">Member row identifier.</param>
    /// <param name="ledgerId">Parent ledger.</param>
    /// <param name="userId">Member user.</param>
    /// <param name="role">Granted role.</param>
    /// <param name="createdBy">Actor snowflake id when known.</param>
    public static LedgerMember Create(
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