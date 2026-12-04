using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Account line for balance-sheet composition (RPT-04).</summary>
public sealed record BalanceSheetAccountLine(
    ulong AccountId,
    string Name,
    AccountType Type,
    decimal FunctionalBalance);

/// <summary>Composes a personal balance sheet from posted functional balances (RPT-04).</summary>
public static class PersonalBalanceSheetComposer
{
    public static PersonalBalanceSheetSnapshot Compose(
        IReadOnlyList<BalanceSheetAccountLine> lines,
        DateOnly asOfOn,
        string functionalCurrencyCode)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentException.ThrowIfNullOrWhiteSpace(functionalCurrencyCode);

        var assets = lines.Where(l => l.Type == AccountType.Asset && l.FunctionalBalance != 0m)
            .OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        var liabilities = lines.Where(l => l.Type == AccountType.Liability && l.FunctionalBalance != 0m)
            .OrderBy(l => l.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var totalAssets = assets.Sum(l => l.FunctionalBalance);
        var totalLiabilities = liabilities.Sum(l => l.FunctionalBalance);
        var netWorth = NetWorthLedgerTotals.FromAccountTypeBalances(new Dictionary<AccountType, decimal>
        {
            [AccountType.Asset] = totalAssets,
            [AccountType.Liability] = totalLiabilities,
        }).NetWorthFunctional;

        return new PersonalBalanceSheetSnapshot(
            asOfOn,
            functionalCurrencyCode.Trim().ToUpperInvariant(),
            assets,
            liabilities,
            totalAssets,
            totalLiabilities,
            netWorth);
    }
}

public sealed record PersonalBalanceSheetSnapshot(
    DateOnly AsOfOn,
    string FunctionalCurrencyCode,
    IReadOnlyList<BalanceSheetAccountLine> Assets,
    IReadOnlyList<BalanceSheetAccountLine> Liabilities,
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorthFunctional);