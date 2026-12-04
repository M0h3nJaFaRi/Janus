using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Ledger balance sheet components at a point in time (AST-07).</summary>
public sealed record NetWorthLedgerTotals(
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorthFunctional)
{
    /// <summary>Builds totals from signed functional balances grouped by account type.</summary>
    public static NetWorthLedgerTotals FromAccountTypeBalances(IReadOnlyDictionary<AccountType, decimal> balances)
    {
        ArgumentNullException.ThrowIfNull(balances);

        var assets = balances.TryGetValue(AccountType.Asset, out var a) ? a : 0m;
        var liabilities = balances.TryGetValue(AccountType.Liability, out var l) ? l : 0m;
        return new NetWorthLedgerTotals(assets, liabilities, assets + liabilities);
    }
}