using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.UnitTests.Reporting;

/// <summary>RPT-09: same input lines produce identical balance sheet at a fixed as-of.</summary>
public sealed class AsOfReportStabilityTests
{
    [Fact]
    public void Balance_sheet_snapshot_is_stable_for_fixed_posted_rows()
    {
        var asOf = new DateOnly(2025, 6, 30);
        var lines = new[]
        {
            new BalanceSheetAccountLine(10, "Brokerage", AccountType.Asset, 500m),
            new BalanceSheetAccountLine(20, "Mortgage", AccountType.Liability, -200m),
        };

        var first = PersonalBalanceSheetComposer.Compose(lines, asOf, "IRR");
        var second = PersonalBalanceSheetComposer.Compose(lines, asOf, "IRR");

        Assert.Equal(first.NetWorthFunctional, second.NetWorthFunctional);
        Assert.Equal(first.TotalAssets, second.TotalAssets);
        Assert.Equal(first.Assets.Count, second.Assets.Count);
    }
}