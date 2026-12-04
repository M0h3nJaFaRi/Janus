using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Services;

public sealed class PersonalBalanceSheetComposerTests
{
    [Fact]
    public void Compose_groups_assets_and_liabilities_and_net_worth()
    {
        var lines = new[]
        {
            new BalanceSheetAccountLine(1, "Cash", AccountType.Asset, 100m),
            new BalanceSheetAccountLine(2, "Loan", AccountType.Liability, -40m),
            new BalanceSheetAccountLine(3, "Empty", AccountType.Asset, 0m),
        };

        var sheet = PersonalBalanceSheetComposer.Compose(lines, new DateOnly(2026, 1, 31), "irr");

        Assert.Equal(100m, sheet.TotalAssets);
        Assert.Equal(-40m, sheet.TotalLiabilities);
        Assert.Equal(60m, sheet.NetWorthFunctional);
        Assert.Single(sheet.Assets);
        Assert.Single(sheet.Liabilities);
    }
}