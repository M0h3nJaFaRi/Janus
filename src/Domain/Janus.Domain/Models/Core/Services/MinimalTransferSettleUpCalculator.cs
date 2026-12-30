namespace Janus.Domain.Models.Core.Services;

/// <summary>Produces a minimal-transfer settle-up plan (CPT-04).</summary>
public static class MinimalTransferSettleUpCalculator
{
    public sealed record Transfer(Guid FromCounterpartyId, Guid ToCounterpartyId, decimal Amount);

    public static IReadOnlyList<Transfer> Compute(IReadOnlyList<ExpenseShareNetBalanceCalculator.NetPosition> nets)
    {
        var creditors = nets.Where(n => n.NetAmount > 0)
            .Select(n => (n.CounterpartyId, Remaining: n.NetAmount))
            .OrderByDescending(x => x.Remaining)
            .ToList();

        var debtors = nets.Where(n => n.NetAmount < 0)
            .Select(n => (n.CounterpartyId, Remaining: -n.NetAmount))
            .OrderByDescending(x => x.Remaining)
            .ToList();

        var transfers = new List<Transfer>();
        var ci = 0;
        var di = 0;

        while (ci < creditors.Count && di < debtors.Count)
        {
            var (creditorId, credLeft) = creditors[ci];
            var (debtorId, debtLeft) = debtors[di];
            var pay = Math.Min(credLeft, debtLeft);

            if (pay > 0)
                transfers.Add(new Transfer(debtorId, creditorId, pay));

            credLeft -= pay;
            debtLeft -= pay;
            creditors[ci] = (creditorId, credLeft);
            debtors[di] = (debtorId, debtLeft);

            if (credLeft <= 0)
                ci++;
            if (debtLeft <= 0)
                di++;
        }

        return transfers;
    }
}