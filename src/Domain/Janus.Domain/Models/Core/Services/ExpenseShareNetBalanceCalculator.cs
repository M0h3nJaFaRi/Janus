using Janus.Domain.Models.Core.Aggregate.ExpenseShares;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Domain.Models.Core.Services;

/// <summary>Aggregates who owes whom across unsettled expense shares (CPT-04).</summary>
public static class ExpenseShareNetBalanceCalculator
{
    public sealed record NetPosition(Guid CounterpartyId, decimal NetAmount);

    /// <summary>
    /// Positive <see cref="NetPosition.NetAmount"/> means others owe this counterparty; negative means they owe others.
    /// </summary>
    public static IReadOnlyList<NetPosition> Compute(
        IReadOnlyList<LedgerExpenseShare> unsettledShares,
        string currencyCode)
    {
        var ledgerCurrency = CurrencyCode.Create(currencyCode);
        var nets = new Dictionary<Guid, decimal>();

        foreach (var share in unsettledShares)
        {
            if (!share.TotalAmount.Currency.Equals(ledgerCurrency))
                continue;

            var payer = share.PaidByCounterpartyId;
            foreach (var p in share.Participants)
            {
                if (!p.OwedAmount.Currency.Equals(ledgerCurrency))
                    continue;

                if (p.CounterpartyId == payer)
                    continue;

                nets.TryGetValue(p.CounterpartyId, out var debtor);
                nets[p.CounterpartyId] = debtor - p.OwedAmount.Amount;

                nets.TryGetValue(payer, out var creditor);
                nets[payer] = creditor + p.OwedAmount.Amount;
            }
        }

        return nets
            .Where(kv => kv.Value != 0)
            .Select(kv => new NetPosition(kv.Key, kv.Value))
            .ToList();
    }
}