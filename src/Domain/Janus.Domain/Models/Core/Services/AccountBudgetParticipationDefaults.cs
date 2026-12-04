using Janus.Domain.Models.Core.Aggregate.Accounts;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Default LED-11 participation when not supplied explicitly.</summary>
public static class AccountBudgetParticipationDefaults
{
    /// <summary>
    /// Liquid asset accounts default on-budget; other asset accounts default off-budget;
    /// non-asset accounts have no participation.
    /// </summary>
    public static BudgetParticipation? ForNewAccount(AccountType type, LiquidAccountKind? liquidKind)
    {
        if (type != AccountType.Asset)
            return null;

        return liquidKind is not null ? BudgetParticipation.OnBudget : BudgetParticipation.OffBudget;
    }

    /// <summary>True when the account should contribute to budget cash-flow opening balance.</summary>
    public static bool ContributesToBudgetCashPool(Account account)
    {
        ArgumentNullException.ThrowIfNull(account);

        return account.Type == AccountType.Asset
            && account.LiquidKind is not null
            && account.BudgetParticipation == BudgetParticipation.OnBudget;
    }

    /// <summary>Non-deposit capital assets should use an off-budget chart account.</summary>
    public static bool AssetKindRequiresOffBudgetAccount(AssetKind assetKind) =>
        assetKind is not AssetKind.Deposit;
}