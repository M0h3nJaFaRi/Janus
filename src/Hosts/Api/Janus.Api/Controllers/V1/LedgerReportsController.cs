using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.Export.Enums;
using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.PeriodComparison;
using Janus.Application.Contracts.Reporting.SpendingByCategory;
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