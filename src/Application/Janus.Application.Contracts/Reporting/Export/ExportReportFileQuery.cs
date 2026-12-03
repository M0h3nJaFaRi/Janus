using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Reporting.Export.Enums;

namespace Janus.Application.Contracts.Reporting.Export;

/// <summary>RPT-08 report export as Excel or PDF.</summary>
public sealed record ExportReportFileQuery(
    Guid LedgerId,
    ReportTypeApi ReportType,
    ReportExportFormatApi Format,
    DateOnly From,
    DateOnly To,
    string? CurrencyCode) : IQuery<ExportFileDto>;