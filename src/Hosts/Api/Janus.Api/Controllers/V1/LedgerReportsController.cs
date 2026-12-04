using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Reporting.AsOf;
using Janus.Application.Contracts.Reporting.AssetProfitLoss;
using Janus.Application.Contracts.Reporting.BalanceSheet;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.Export.Enums;
using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.NetWorthTrend;
using Janus.Application.Contracts.Reporting.PeriodComparison;
using Janus.Application.Contracts.Reporting.SpendingByCategory;
using Janus.Application.Contracts.Reporting.TaxDeductible;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/reports")]
public sealed class LedgerReportsController(IQueryBus queries) : ControllerV1
{
    [HttpGet("spending-by-category")]
    public async Task<IActionResult> SpendingByCategoryAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] string? currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetSpendingByCategoryReportQuery(ledgerId, from, to, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("period-comparison")]
    public async Task<IActionResult> PeriodComparisonAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] Guid[] periodIds,
        [FromQuery] string? currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetBudgetPeriodComparisonReportQuery(ledgerId, periodIds, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("balance-sheet")]
    public async Task<IActionResult> BalanceSheetAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? asOf,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetBalanceSheetReportQuery(ledgerId, asOf), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("asset-profit-loss")]
    public async Task<IActionResult> AssetProfitLossAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? asOf,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetAssetProfitLossReportQuery(ledgerId, asOf), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("net-worth-trend")]
    public async Task<IActionResult> NetWorthTrendAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetNetWorthTrendReportQuery(ledgerId, from, to), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("tax-deductible-expenses")]
    public async Task<IActionResult> TaxDeductibleExpensesAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] string? currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetTaxDeductibleExpenseReportQuery(ledgerId, from, to, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("as-of")]
    public async Task<IActionResult> AsOfAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly asOf,
        [FromQuery] DateOnly? inflationBaseOn,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetAsOfReportQuery(ledgerId, asOf, inflationBaseOn), cancellationToken)
            .ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("income-vs-expense")]
    public async Task<IActionResult> IncomeVsExpenseAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] string? currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new GetIncomeVsExpenseReportQuery(ledgerId, from, to, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("spending-by-category/export")]
    public async Task<IActionResult> ExportSpendingByCategoryAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] string? currencyCode,
        [FromQuery] ReportExportFormatApi format = ReportExportFormatApi.Excel,
        CancellationToken cancellationToken = default)
    {
        var file = await queries.SendAsync(
            new ExportReportFileQuery(ledgerId, ReportTypeApi.SpendingByCategory, format, from, to, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    [HttpGet("income-vs-expense/export")]
    public async Task<IActionResult> ExportIncomeVsExpenseAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        [FromQuery] string? currencyCode,
        [FromQuery] ReportExportFormatApi format = ReportExportFormatApi.Excel,
        CancellationToken cancellationToken = default)
    {
        var file = await queries.SendAsync(
            new ExportReportFileQuery(ledgerId, ReportTypeApi.IncomeVsExpense, format, from, to, currencyCode),
            cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }
}