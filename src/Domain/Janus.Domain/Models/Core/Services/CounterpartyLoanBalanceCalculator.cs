using Janus.Domain.Models.Core.Aggregate.Counterparties.Enums;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>
/// Receivable and payable balances per currency from loan ledger rows (CPT-01).
/// </summary>
public static class CounterpartyLoanBalanceCalculator
{
    /// <summary>Snapshot of one entry for balance aggregation.</summary>
    public readonly record struct EntryLine(CounterpartyLoanEntryKind Kind, Money Amount);

    /// <summary>Receivable and payable nets for a single currency.</summary>
    public readonly record struct Balances(Money Receivable, Money Payable);

    /// <summary>
    /// Computes receivable and payable balances for <paramref name="currencyCode"/> from <paramref name="entries"/>.
    /// </summary>
    public static Balances Compute(IReadOnlyList<EntryLine> entries, string currencyCode)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentException.ThrowIfNullOrWhiteSpace(currencyCode);

        var openReceivable = 0m;
        var settleReceivable = 0m;
        var openPayable = 0m;
        var settlePayable = 0m;

        foreach (var line in entries)
        {
            if (!string.Equals(line.Amount.Currency.Value, currencyCode, StringComparison.OrdinalIgnoreCase))
                continue;

            switch (line.Kind)
            {
                case CounterpartyLoanEntryKind.OpenReceivable:
                    openReceivable += line.Amount.Amount;
                    break;
                case CounterpartyLoanEntryKind.SettleReceivable:
                    settleReceivable += line.Amount.Amount;
                    break;
                case CounterpartyLoanEntryKind.OpenPayable:
                    openPayable += line.Amount.Amount;
                    break;
                case CounterpartyLoanEntryKind.SettlePayable:
                    settlePayable += line.Amount.Amount;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(entries), line.Kind, "Unknown loan entry kind.");
            }
        }

        var currency = CurrencyCode.Create(currencyCode);
        var receivable = Money.Create(openReceivable - settleReceivable, currency);
        var payable = Money.Create(openPayable - settlePayable, currency);
        return new Balances(receivable, payable);
    }
}