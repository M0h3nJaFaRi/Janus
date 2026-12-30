namespace Janus.Domain.Models.Core.Services.Assets;

/// <summary>AST-12 portfolio income from deposit interest accruals and categorized dividend income.</summary>
public static class PortfolioIncomeSummarizer
{
    public sealed record DepositInterestLine(Guid AssetId, string AssetName, DateOnly PeriodEndOn, decimal Amount, string CurrencyCode);

    public sealed record DividendLine(Guid? CategoryId, string? CategoryName, DateOnly ReceivedOn, decimal Amount, string CurrencyCode);

    public sealed record IncomeTotal(string IncomeType, decimal Amount, string CurrencyCode);

    public sealed record Result(
        DateOnly From,
        DateOnly To,
        IReadOnlyList<DepositInterestLine> DepositInterest,
        IReadOnlyList<DividendLine> Dividends,
        IReadOnlyList<IncomeTotal> TotalsByCurrency);

    public static Result Summarize(
        DateOnly from,
        DateOnly to,
        IReadOnlyList<DepositInterestLine> depositInterest,
        IReadOnlyList<DividendLine> dividends)
    {
        ArgumentNullException.ThrowIfNull(depositInterest);
        ArgumentNullException.ThrowIfNull(dividends);

        var depositFiltered = depositInterest
            .Where(l => l.PeriodEndOn >= from && l.PeriodEndOn <= to)
            .ToList();
        var dividendFiltered = dividends
            .Where(l => l.ReceivedOn >= from && l.ReceivedOn <= to)
            .ToList();

        var totals = new Dictionary<string, (decimal Deposit, decimal Dividend)>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in depositFiltered)
        {
            totals.TryGetValue(line.CurrencyCode, out var bucket);
            bucket.Deposit += line.Amount;
            totals[line.CurrencyCode] = bucket;
        }

        foreach (var line in dividendFiltered)
        {
            totals.TryGetValue(line.CurrencyCode, out var bucket);
            bucket.Dividend += line.Amount;
            totals[line.CurrencyCode] = bucket;
        }

        var totalRows = new List<IncomeTotal>();
        foreach (var (currency, bucket) in totals.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
        {
            if (bucket.Deposit != 0m)
                totalRows.Add(new IncomeTotal("deposit_interest", bucket.Deposit, currency));
            if (bucket.Dividend != 0m)
                totalRows.Add(new IncomeTotal("dividends", bucket.Dividend, currency));
        }

        return new Result(from, to, depositFiltered, dividendFiltered, totalRows);
    }
}