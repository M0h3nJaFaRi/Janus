using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Collaboration;

namespace Janus.Domain.UnitTests.Collaboration;

public sealed class LedgerPermissionCatalogTests
{
    [Fact]
    public void Viewer_catalog_matches_adr_viewer_allow_list()
    {
        var viewer = LedgerPermissionCatalog.ForRole(LedgerMemberRole.Viewer);
        Assert.DoesNotContain(LedgerPermission.WriteLedgerData, viewer);
        Assert.Contains(LedgerPermission.ReadLedgerData, viewer);
        Assert.Contains(LedgerPermission.ViewCounterparties, viewer);
    }

    [Fact]
    public void Editor_includes_write_and_denies_member_admin()
    {
        var editor = LedgerPermissionCatalog.ForRole(LedgerMemberRole.Editor);
        Assert.Contains(LedgerPermission.WriteLedgerData, editor);
        Assert.DoesNotContain(LedgerPermission.ManageMembers, editor);
        Assert.Contains(LedgerPermission.ViewWebhookDiagnostics, editor);
    }

    [Fact]
    public void Owner_includes_all_defined_permissions()
    {
        var all = Enum.GetValues<LedgerPermission>();
        var owner = LedgerPermissionCatalog.ForRole(LedgerMemberRole.Owner);
        Assert.Equal(all.Length, owner.Count);
    }
}