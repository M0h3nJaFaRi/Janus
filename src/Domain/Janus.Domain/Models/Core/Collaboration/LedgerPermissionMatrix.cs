using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

namespace Janus.Domain.Models.Core.Collaboration;

/// <summary>
/// Central owner/editor/viewer capability matrix (ADR 0017).
/// </summary>
public static class LedgerPermissionMatrix
{
    private static readonly LedgerPermission[] ViewerAllowed =
    [
        LedgerPermission.ReadLedgerData,
        LedgerPermission.ViewCounterparties,
        LedgerPermission.ViewExpenseShares,
        LedgerPermission.ViewProjects,
        LedgerPermission.ExecutePlanningReadModels,
        LedgerPermission.ViewHealthScoreAndSummaries,
    ];

    private static readonly LedgerPermission[] EditorDenied =
    [
        LedgerPermission.ManageLedgerSettings,
        LedgerPermission.ManageMembers,
        LedgerPermission.ManageWebhookSubscriptions,
    ];

    /// <summary>
    /// Returns whether <paramref name="role"/> may perform <paramref name="permission"/>.
    /// </summary>
    public static bool IsAllowed(LedgerMemberRole role, LedgerPermission permission)
    {
        if (role == LedgerMemberRole.Owner)
            return true;

        if (role == LedgerMemberRole.Editor)
            return !EditorDenied.Contains(permission);

        if (role == LedgerMemberRole.Viewer)
            return ViewerAllowed.Contains(permission);

        return false;
    }
}