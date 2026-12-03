using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Janus.Application.Contracts.Ingestion;
using Janus.Application.Contracts.Ingestion.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;
using Janus.Application.Ingestion.Ports;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Ingestion;

/// <summary>
/// Maps tabular import rows to preview DTOs (ING-01).
/// </summary>
public sealed class LedgerImportRowParser(ISpreadsheetTabularReader reader)
{
    public IReadOnlyList<ImportRowPreviewDto> Parse(
        Guid ledgerId,
        ImportFileFormatApi format,
        ImportColumnMappingDto mapping,
        byte[] fileContent,
        string defaultCurrencyCode,
        bool amountIsToman)
    {
        using var stream = new MemoryStream(fileContent, writable: false);
        var rows = reader.ReadRows(stream, format);

        var results = new List<ImportRowPreviewDto>(rows.Count);
        var rowNumber = 1;
        foreach (var row in rows)
        {
            rowNumber++;
            results.Add(ParseRow(ledgerId, rowNumber, row, mapping, defaultCurrencyCode, amountIsToman));
        }

        return results;
    }

    private static ImportRowPreviewDto ParseRow(
        Guid ledgerId,
        int rowNumber,
        IReadOnlyDictionary<string, string?> row,
        ImportColumnMappingDto mapping,
        string defaultCurrencyCode,
        bool amountIsToman)
    {
        var errors = new List<string>();

        row.TryGetValue(mapping.DateColumn, out var dateRaw);
        row.TryGetValue(mapping.AmountColumn, out var amountRaw);
        row.TryGetValue(mapping.MemoColumn, out var memo);

        string? kindRaw = null;
        if (mapping.KindColumn is not null)
            row.TryGetValue(mapping.KindColumn, out kindRaw);

        string? accountCode = null;
        if (mapping.LiquidAccountCodeColumn is not null)
            row.TryGetValue(mapping.LiquidAccountCodeColumn, out accountCode);

        string? categoryName = null;
        if (mapping.CategoryNameColumn is not null)
            row.TryGetValue(mapping.CategoryNameColumn, out categoryName);

        decimal? amount = null;
        if (!ImportTextNormalization.TryParseAmount(amountRaw, amountIsToman, out var parsedAmount))
            errors.Add("Invalid amount.");
        else
            amount = parsedAmount;

        DateOnly? occurredOn = null;
        if (!TryParseImportDate(dateRaw, out var date))
            errors.Add("Invalid date.");
        else
            occurredOn = date;

        var kind = ParseKind(kindRaw);

        var hash = ComputeRowHash(
            ledgerId,
            kind,
            amount,
            defaultCurrencyCode,
            occurredOn,
            memo,
            accountCode,
            categoryName);

        return new ImportRowPreviewDto(
            rowNumber,
            hash,
            kind,
            amount,
            defaultCurrencyCode.ToUpperInvariant(),
            occurredOn,
            string.IsNullOrWhiteSpace(memo) ? null : memo!.Trim(),
            string.IsNullOrWhiteSpace(accountCode) ? null : accountCode!.Trim(),
            string.IsNullOrWhiteSpace(categoryName) ? null : categoryName!.Trim(),
            WillSkipAsDuplicate: false,
            errors);
    }

    public static bool TryParseImportDate(string? raw, out DateOnly date)
    {
        date = default;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        var normalized = ImportTextNormalization.NormalizeDigits(raw.Trim());

        var parts = normalized.Split('/', '-', '.');
        if (parts.Length == 3
            && int.TryParse(parts[0], out var y)
            && int.TryParse(parts[1], out var m)
            && int.TryParse(parts[2], out var d)
            && y is >= 1300 and <= 1600)
        {
            date = JalaliCalendarConversion.ToGregorian(y, m, d);
            return true;
        }

        if (DateOnly.TryParse(normalized, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            return true;

        return false;
    }

    public static LedgerTransactionKindApi? ParseKind(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return LedgerTransactionKindApi.Expense;

        var v = ImportTextNormalization.NormalizeDigits(raw.Trim()).ToLowerInvariant();
        return v switch
        {
            "income" or "درآمد" or "in" => LedgerTransactionKindApi.Income,
            "expense" or "هزینه" or "out" => LedgerTransactionKindApi.Expense,
            "transfer" => null,
            _ => LedgerTransactionKindApi.Expense,
        };
    }

    public static string ComputeRowHash(
        Guid ledgerId,
        LedgerTransactionKindApi? kind,
        decimal? amount,
        string currency,
        DateOnly? occurredOn,
        string? memo,
        string? accountCode,
        string? categoryName)
    {
        var payload = string.Join('|',
            ledgerId,
            kind,
            amount,
            currency.ToUpperInvariant(),
            occurredOn,
            memo?.Trim() ?? string.Empty,
            accountCode?.Trim() ?? string.Empty,
            categoryName?.Trim() ?? string.Empty);

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }
}