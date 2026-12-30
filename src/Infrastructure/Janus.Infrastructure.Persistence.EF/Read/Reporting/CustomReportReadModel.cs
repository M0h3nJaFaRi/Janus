using Janus.Application.Contracts.CustomReports.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Application.Reporting.CustomReports;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Infrastructure.Persistence.EF.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.Read.Reporting;

/// <summary>
/// Allow-list-only custom report execution (RPT-12).
/// </summary>
public sealed class CustomReportReadModel(JanusDbContext db) : ICustomReportReadModel
{
    public async Task<CustomReportExecutionResult> ExecuteAsync(
        Guid ledgerId,
        CompiledCustomReport compiled,
        CancellationToken cancellationToken)
    {
        var txQuery = db.LedgerTransactions.AsNoTracking()
            .Where(t => t.LedgerId == ledgerId);

        if (compiled.OccurredFrom is not null)
            txQuery = txQuery.Where(t => t.OccurredOn >= compiled.OccurredFrom.Value);
        if (compiled.OccurredTo is not null)
            txQuery = txQuery.Where(t => t.OccurredOn <= compiled.OccurredTo.Value);

        if (compiled.TransactionKinds.Count > 0)
        {
            var kinds = compiled.TransactionKinds.Select(k => (LedgerTransactionKind)(byte)k).ToList();
            txQuery = txQuery.Where(t => kinds.Contains(t.Kind));
        }

        if (compiled.CurrencyCodes.Count > 0)
            txQuery = txQuery.Where(t => compiled.CurrencyCodes.Contains(t.CurrencyCode));

        var transactions = await txQuery
            .Select(t => new TransactionProjection(
                t.Id,
                t.OccurredOn,
                t.Kind,
                t.CurrencyCode,
                t.Amount))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (transactions.Count == 0)
        {
            return new CustomReportExecutionResult(
                compiled.Dimensions.Select(d => CustomReportCatalog.GetDescription(d)).ToList(),
                compiled.Measures.Select(m => CustomReportCatalog.GetDescription(m)).ToList(),
                [],
                false,
                compiled.RowLimit);
        }

        var transactionIds = transactions.Select(t => t.Id).ToList();
        var primaryCategories = await (
                from split in db.LedgerTransactionCategorySplits.AsNoTracking()
                join category in db.TransactionCategories.AsNoTracking() on split.CategoryId equals category.Id
                where split.LedgerId == ledgerId && transactionIds.Contains(split.LedgerTransactionId)
                orderby split.Amount descending
                select new { split.LedgerTransactionId, category.Name })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var categoryByTransaction = primaryCategories
            .GroupBy(x => x.LedgerTransactionId)
            .ToDictionary(g => g.Key, g => g.First().Name);

        var rows = transactions.Select(t =>
        {
            categoryByTransaction.TryGetValue(t.Id, out var categoryName);
            return new TransactionProjection(
                t.Id,
                t.OccurredOn,
                t.Kind,
                t.CurrencyCode,
                t.Amount) with { PrimaryCategoryName = categoryName };
        });

        var grouped = GroupRows(rows, compiled.Dimensions, compiled.Measures);
        var ordered = grouped
            .OrderByDescending(r => r.MeasureValues.FirstOrDefault())
            .Take(compiled.RowLimit + 1)
            .ToList();

        var truncated = ordered.Count > compiled.RowLimit;
        if (truncated)
            ordered = ordered.Take(compiled.RowLimit).ToList();

        return new CustomReportExecutionResult(
            compiled.Dimensions.Select(d => CustomReportCatalog.GetDescription(d)).ToList(),
            compiled.Measures.Select(m => CustomReportCatalog.GetDescription(m)).ToList(),
            ordered,
            truncated,
            compiled.RowLimit);
    }

    private static List<CustomReportExecutionRow> GroupRows(
        IEnumerable<TransactionProjection> rows,
        IReadOnlyList<CustomReportDimensionApi> dimensions,
        IReadOnlyList<CustomReportMeasureApi> measures)
    {
        var groups = rows.GroupBy(
            r => string.Join('\u001f', BuildDimensionKey(r, dimensions)));
        var result = new List<CustomReportExecutionRow>();

        foreach (var group in groups)
        {
            var dimensionValues = BuildDimensionKey(group.First(), dimensions);
            var measureValues = measures.Select(m => ComputeMeasure(group, m)).ToList();
            result.Add(new CustomReportExecutionRow(dimensionValues, measureValues));
        }

        return result;
    }

    private static IReadOnlyList<string?> BuildDimensionKey(TransactionProjection row, IReadOnlyList<CustomReportDimensionApi> dimensions)
    {
        var values = new List<string?>(dimensions.Count);
        foreach (var dimension in dimensions)
        {
            values.Add(dimension switch
            {
                CustomReportDimensionApi.OccurredYear => row.OccurredOn.Year.ToString(System.Globalization.CultureInfo.InvariantCulture),
                CustomReportDimensionApi.OccurredMonth => row.OccurredOn.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture),
                CustomReportDimensionApi.TransactionKind => ((LedgerTransactionKindApi)(byte)row.Kind).ToString(),
                CustomReportDimensionApi.CurrencyCode => row.CurrencyCode,
                CustomReportDimensionApi.PrimaryCategoryName => row.PrimaryCategoryName ?? "(uncategorized)",
                _ => null,
            });
        }

        return values;
    }

    private static decimal ComputeMeasure(IEnumerable<TransactionProjection> group, CustomReportMeasureApi measure) =>
        measure switch
        {
            CustomReportMeasureApi.AmountSum => group.Sum(t => t.Amount),
            CustomReportMeasureApi.TransactionCount => group.Count(),
            _ => 0m,
        };

    private sealed record TransactionProjection(
        Guid Id,
        DateOnly OccurredOn,
        LedgerTransactionKind Kind,
        string CurrencyCode,
        decimal Amount)
    {
        public string? PrimaryCategoryName { get; init; }
    }
}