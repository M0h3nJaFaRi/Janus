namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

/// <summary>
/// Lifecycle of a ledger email invitation (CPT-02).
/// </summary>
public enum LedgerInvitationStatus : byte
{
    Pending = 0,
    Accepted = 1,
    Revoked = 2,
    Expired = 3,
}