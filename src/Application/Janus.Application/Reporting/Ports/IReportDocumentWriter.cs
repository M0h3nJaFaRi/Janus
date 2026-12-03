using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.SpendingByCategory;

namespace Janus.Application.Reporting.Ports;

/// <summary>Excel/PDF report writers (RPT-08).</summary>
public interface IReportDocumentWriter
{
    ExportFileDto WriteSpendingByCategory(SpendingByCategoryReportDto report, bool asPdf);

    ExportFileDto WriteIncomeVsExpense(IncomeVsExpenseReportDto report, bool asPdf);

    ExportFileDto WriteFullLedgerExcel(LedgerFullExportPayloadDto payload);
}