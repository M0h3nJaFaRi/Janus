using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Collaboration;

/// <summary>
/// Effective permissions for a ledger role (IDN-03 UI catalog).
/// </summary>
public static class LedgerPermissionCatalog
{
    /// <summary>
    /// Returns all capabilities granted to <paramref name="role"/> per ADR 0017.
    /// </summary>
    public static IReadOnlyList<LedgerPermission> ForRole(LedgerMemberRole role) =>
        Enum.GetValues<LedgerPermission>().Where(p => LedgerPermissionMatrix.IsAllowed(role, p)).ToList();
}