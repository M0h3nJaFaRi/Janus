using Common.Application.Exceptions.Adapters;
using Janus.Application.Contracts.CustomReports;
using Janus.Application.Contracts.CustomReports.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Application.Reporting.CustomReports;
using Xunit;

namespace Janus.Application.UnitTests.Reporting;

public sealed class CustomReportCompilerTests
{
    [Fact]
    public void Compile_accepts_minimal_valid_spec()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.CurrencyCode],
            [CustomReportMeasureApi.AmountSum],
            null,
            null);

        var compiled = CustomReportCompiler.Compile(spec);
        Assert.Equal(CustomReportCatalog.DefaultRowLimit, compiled.RowLimit);
    }

    [Fact]
    public void Compile_rejects_duplicate_dimensions()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.CurrencyCode, CustomReportDimensionApi.CurrencyCode],
            [CustomReportMeasureApi.TransactionCount],
            null,
            null);

        Assert.Throws<ValidationException>(() => CustomReportCompiler.Compile(spec));
    }

    [Fact]
    public void Compile_rejects_oversized_dimension_list()
    {
        var spec = new CustomReportQuerySpecDto(
            Enum.GetValues<CustomReportDimensionApi>().Take(CustomReportCatalog.MaxDimensions + 1).ToList(),
            [CustomReportMeasureApi.TransactionCount],
            null,
            null);

        Assert.Throws<ValidationException>(() => CustomReportCompiler.Compile(spec));
    }

    [Fact]
    public void Compile_rejects_sql_injection_in_currency_filter()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.OccurredYear],
            [CustomReportMeasureApi.AmountSum],
            new CustomReportFilterDto(null, null, null, ["'; DROP TABLE ledger; --"]),
            null);

        Assert.Throws<ValidationException>(() => CustomReportCompiler.Compile(spec));
    }

    [Fact]
    public void Compile_rejects_row_limit_above_max()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.TransactionKind],
            [CustomReportMeasureApi.TransactionCount],
            null,
            CustomReportCatalog.MaxRowLimit + 1);

        Assert.Throws<ValidationException>(() => CustomReportCompiler.Compile(spec));
    }

    [Fact]
    public void Compile_rejects_inverted_date_range()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.OccurredMonth],
            [CustomReportMeasureApi.AmountSum],
            new CustomReportFilterDto(new DateOnly(2026, 1, 1), new DateOnly(2025, 1, 1), null, null),
            null);

        Assert.Throws<ValidationException>(() => CustomReportCompiler.Compile(spec));
    }

    [Fact]
    public void Compile_accepts_transaction_kind_filter()
    {
        var spec = new CustomReportQuerySpecDto(
            [CustomReportDimensionApi.PrimaryCategoryName],
            [CustomReportMeasureApi.AmountSum, CustomReportMeasureApi.TransactionCount],
            new CustomReportFilterDto(
                new DateOnly(2025, 1, 1),
                new DateOnly(2026, 1, 1),
                [LedgerTransactionKindApi.Expense],
                ["IRR"]),
            100);

        var compiled = CustomReportCompiler.Compile(spec);
        Assert.Equal(100, compiled.RowLimit);
        Assert.Single(compiled.TransactionKinds);
        Assert.Equal("IRR", compiled.CurrencyCodes[0]);
    }
}