using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Collaboration;
using Xunit;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class LedgerPermissionMatrixTests
{
    public static IEnumerable<object[]> AllRolePermissionPairs()
    {
        foreach (LedgerMemberRole role in Enum.GetValues<LedgerMemberRole>())
        {
            foreach (LedgerPermission permission in Enum.GetValues<LedgerPermission>())
                yield return [role, permission, Expected(role, permission)];
        }
    }

    [Theory]
    [MemberData(nameof(AllRolePermissionPairs))]
    public void IsAllowed_matches_adr_table(LedgerMemberRole role, LedgerPermission permission, bool expected)
    {
        Assert.Equal(expected, LedgerPermissionMatrix.IsAllowed(role, permission));
    }

    private static bool Expected(LedgerMemberRole role, LedgerPermission permission) => role switch
    {
        LedgerMemberRole.Owner => true,
        LedgerMemberRole.Editor => permission is not (
            LedgerPermission.ManageLedgerSettings
            or LedgerPermission.ManageMembers
            or LedgerPermission.ManageWebhookSubscriptions),
        LedgerMemberRole.Viewer => permission is
            LedgerPermission.ReadLedgerData
            or LedgerPermission.ViewCounterparties
            or LedgerPermission.ViewExpenseShares
            or LedgerPermission.ViewProjects
            or LedgerPermission.ExecutePlanningReadModels
            or LedgerPermission.ViewHealthScoreAndSummaries,
        _ => false,
    };
}