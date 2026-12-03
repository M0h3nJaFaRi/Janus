using ClosedXML.Excel;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.SpendingByCategory;
using Janus.Application.Reporting.Ports;
using System.Text;

namespace Janus.Infrastructure.Reporting;

public sealed class ReportDocumentWriter : IReportDocumentWriter
{
    public ExportFileDto WriteSpendingByCategory(SpendingByCategoryReportDto report, bool asPdf)
    {
        if (asPdf)
            return WritePdf(
                "spending-by-category",
                ["JalaliYear", "JalaliMonth", "Category", "Currency", "Amount"],
                report.Rows.Select(r => new[]
                {
                    r.JalaliYear.ToString(),
                    r.JalaliMonth.ToString(),
                    r.CategoryName,
                    r.CurrencyCode,
                    r.Amount.ToString("0.####"),
                }));

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Spending");
        sheet.Cell(1, 1).Value = "JalaliYear";
        sheet.Cell(1, 2).Value = "JalaliMonth";
        sheet.Cell(1, 3).Value = "Category";
        sheet.Cell(1, 4).Value = "Currency";
        sheet.Cell(1, 5).Value = "Amount";

        var row = 2;
        foreach (var item in report.Rows)
        {
            sheet.Cell(row, 1).Value = item.JalaliYear;
            sheet.Cell(row, 2).Value = item.JalaliMonth;
            sheet.Cell(row, 3).Value = item.CategoryName;
            sheet.Cell(row, 4).Value = item.CurrencyCode;
            sheet.Cell(row, 5).Value = item.Amount;
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new ExportFileDto("spending-by-category.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
    }

    public ExportFileDto WriteIncomeVsExpense(IncomeVsExpenseReportDto report, bool asPdf)
    {
        if (asPdf)
            return WritePdf(
                "income-vs-expense",
                ["JalaliYear", "JalaliMonth", "Currency", "Income", "Expense", "Net"],
                report.Rows.Select(r => new[]
                {
                    r.JalaliYear.ToString(),
                    r.JalaliMonth.ToString(),
                    r.CurrencyCode,
                    r.Income.ToString("0.####"),
                    r.Expense.ToString("0.####"),
                    r.Net.ToString("0.####"),
                }));

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("IncomeVsExpense");
        sheet.Cell(1, 1).Value = "JalaliYear";
        sheet.Cell(1, 2).Value = "JalaliMonth";
        sheet.Cell(1, 3).Value = "Currency";
        sheet.Cell(1, 4).Value = "Income";
        sheet.Cell(1, 5).Value = "Expense";
        sheet.Cell(1, 6).Value = "Net";

        var row = 2;
        foreach (var item in report.Rows)
        {
            sheet.Cell(row, 1).Value = item.JalaliYear;
            sheet.Cell(row, 2).Value = item.JalaliMonth;
            sheet.Cell(row, 3).Value = item.CurrencyCode;
            sheet.Cell(row, 4).Value = item.Income;
            sheet.Cell(row, 5).Value = item.Expense;
            sheet.Cell(row, 6).Value = item.Net;
            row++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new ExportFileDto("income-vs-expense.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
    }

    public ExportFileDto WriteFullLedgerExcel(LedgerFullExportPayloadDto payload)
    {
        using var workbook = new XLWorkbook();

        var accounts = workbook.Worksheets.Add("Accounts");
        accounts.Cell(1, 1).Value = "Id";
        accounts.Cell(1, 2).Value = "Name";
        accounts.Cell(1, 3).Value = "Type";
        accounts.Cell(1, 4).Value = "LiquidKind";
        accounts.Cell(1, 5).Value = "Currency";
        var aRow = 2;
        foreach (var account in payload.Accounts)
        {
            accounts.Cell(aRow, 1).Value = account.Id.ToString();
            accounts.Cell(aRow, 2).Value = account.Name;
            accounts.Cell(aRow, 3).Value = account.Type.ToString();
            accounts.Cell(aRow, 4).Value = account.LiquidKind?.ToString();
            accounts.Cell(aRow, 5).Value = account.CurrencyCode;
            aRow++;
        }

        var transactions = workbook.Worksheets.Add("Transactions");
        transactions.Cell(1, 1).Value = "Id";
        transactions.Cell(1, 2).Value = "Kind";
        transactions.Cell(1, 3).Value = "OccurredOn";
        transactions.Cell(1, 4).Value = "Amount";
        transactions.Cell(1, 5).Value = "Currency";
        transactions.Cell(1, 6).Value = "Memo";
        var tRow = 2;
        foreach (var tx in payload.Transactions)
        {
            transactions.Cell(tRow, 1).Value = tx.Id.ToString();
            transactions.Cell(tRow, 2).Value = tx.Kind.ToString();
            transactions.Cell(tRow, 3).Value = tx.OccurredOn.ToString("O");
            transactions.Cell(tRow, 4).Value = tx.Amount;
            transactions.Cell(tRow, 5).Value = tx.CurrencyCode;
            transactions.Cell(tRow, 6).Value = tx.Memo;
            tRow++;
        }

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return new ExportFileDto($"ledger-{payload.Ledger.Id:N}-export.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", stream.ToArray());
    }

    private static ExportFileDto WritePdf(string baseName, IReadOnlyList<string> headers, IEnumerable<string[]> rows)
    {
        var content = new StringBuilder();
        content.AppendLine(string.Join(" | ", headers));
        foreach (var row in rows)
            content.AppendLine(string.Join(" | ", row));

        var bytes = SimplePdfWriter.WriteTextDocument(baseName, content.ToString());
        return new ExportFileDto($"{baseName}.pdf", "application/pdf", bytes);
    }
}