using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Domain.UnitTests.Collaboration;

/// <summary>ADR 0017: UI catalog must mirror <see cref="LedgerPermissionMatrix"/> for every role × permission.</summary>
public sealed class LedgerPermissionCatalogParityTests
{
    public static IEnumerable<object[]> AllRolePermissionPairs()
    {
        foreach (LedgerMemberRole role in Enum.GetValues<LedgerMemberRole>())
        {
            foreach (LedgerPermission permission in Enum.GetValues<LedgerPermission>())
                yield return [role, permission];
        }
    }

    [Theory]
    [MemberData(nameof(AllRolePermissionPairs))]
    public void ForRole_contains_permission_iff_matrix_allows(LedgerMemberRole role, LedgerPermission permission)
    {
        var catalog = LedgerPermissionCatalog.ForRole(role);
        var matrixAllows = LedgerPermissionMatrix.IsAllowed(role, permission);

        Assert.Equal(matrixAllows, catalog.Contains(permission));
    }

    [Fact]
    public void ForRole_lists_are_sorted_by_enum_order_for_stable_ui()
    {
        foreach (LedgerMemberRole role in Enum.GetValues<LedgerMemberRole>())
        {
            var catalog = LedgerPermissionCatalog.ForRole(role);
            var ordered = catalog.OrderBy(p => (byte)p).ToList();
            Assert.Equal(ordered, catalog);
        }
    }
}