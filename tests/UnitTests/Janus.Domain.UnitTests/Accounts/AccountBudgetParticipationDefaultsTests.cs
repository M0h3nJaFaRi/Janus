using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Domain.UnitTests.Accounts;

public sealed class AccountBudgetParticipationDefaultsTests
{
    [Fact]
    public void Liquid_asset_defaults_on_budget()
    {
        var participation = AccountBudgetParticipationDefaults.ForNewAccount(
            AccountType.Asset,
            LiquidAccountKind.Bank);

        Assert.Equal(BudgetParticipation.OnBudget, participation);
    }

    [Fact]
    public void Non_liquid_asset_defaults_off_budget()
    {
        var participation = AccountBudgetParticipationDefaults.ForNewAccount(AccountType.Asset, liquidKind: null);
        Assert.Equal(BudgetParticipation.OffBudget, participation);
    }

    [Fact]
    public void Cash_pool_excludes_off_budget_liquid()
    {
        var onBudget = Account.Create(
            Guid.NewGuid(),
            "Checking",
            AccountType.Asset,
            "IRR",
            liquidKind: LiquidAccountKind.Bank,
            budgetParticipation: BudgetParticipation.OnBudget);

        var offBudget = Account.Create(
            Guid.NewGuid(),
            "Tracking",
            AccountType.Asset,
            "IRR",
            liquidKind: LiquidAccountKind.Cash,
            budgetParticipation: BudgetParticipation.OffBudget);

        Assert.True(AccountBudgetParticipationDefaults.ContributesToBudgetCashPool(onBudget));
        Assert.False(AccountBudgetParticipationDefaults.ContributesToBudgetCashPool(offBudget));
    }
}