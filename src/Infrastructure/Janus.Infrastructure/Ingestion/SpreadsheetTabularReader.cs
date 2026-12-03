using System.Text;
using ClosedXML.Excel;
using Janus.Application.Contracts.Ingestion.Enums;
using Janus.Application.Ingestion.Ports;

namespace Janus.Infrastructure.Ingestion;

/// <summary>
/// CSV and Xlsx tabular reader (ING-01).
/// </summary>
public sealed class SpreadsheetTabularReader : ISpreadsheetTabularReader
{
    public IReadOnlyList<IReadOnlyDictionary<string, string?>> ReadRows(
        Stream stream,
        ImportFileFormatApi format,
        bool firstRowIsHeader = true)
    {
        return format switch
        {
            ImportFileFormatApi.Csv => ReadCsv(stream, firstRowIsHeader),
            ImportFileFormatApi.Xlsx => ReadXlsx(stream, firstRowIsHeader),
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string?>> ReadCsv(Stream stream, bool firstRowIsHeader)
    {
        using var reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
                lines.Add(line);
        }

        if (lines.Count == 0)
            return [];

        var headers = firstRowIsHeader
            ? SplitCsvLine(lines[0])
            : lines[0].Split(',', StringSplitOptions.TrimEntries).Select((_, i) => $"col{i + 1}").ToArray();

        var start = firstRowIsHeader ? 1 : 0;
        var rows = new List<IReadOnlyDictionary<string, string?>>(lines.Count - start);

        for (var i = start; i < lines.Count; i++)
        {
            var values = SplitCsvLine(lines[i]);
            var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            for (var c = 0; c < headers.Length; c++)
            {
                var value = c < values.Length ? values[c] : null;
                dict[headers[c]] = string.IsNullOrWhiteSpace(value) ? null : value;
            }

            rows.Add(dict);
        }

        return rows;
    }

    private static string[] SplitCsvLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        foreach (var ch in line)
        {
            switch (ch)
            {
                case '"':
                    inQuotes = !inQuotes;
                    break;
                case ',' when !inQuotes:
                    values.Add(current.ToString().Trim());
                    current.Clear();
                    break;
                default:
                    current.Append(ch);
                    break;
            }
        }

        values.Add(current.ToString().Trim());
        return values.ToArray();
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string?>> ReadXlsx(Stream stream, bool firstRowIsHeader)
    {
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheets.First();
        var used = worksheet.RangeUsed();
        if (used is null)
            return [];

        var rowCount = used.RowCount();
        var colCount = used.ColumnCount();
        if (rowCount == 0)
            return [];

        var headers = new string[colCount];
        var startRow = 1;

        if (firstRowIsHeader)
        {
            for (var c = 1; c <= colCount; c++)
                headers[c - 1] = worksheet.Cell(1, c).GetString().Trim();
            startRow = 2;
        }
        else
        {
            for (var c = 0; c < colCount; c++)
                headers[c] = $"col{c + 1}";
        }

        var rows = new List<IReadOnlyDictionary<string, string?>>(rowCount);

        for (var r = startRow; r <= rowCount; r++)
        {
            var dict = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var empty = true;
            for (var c = 1; c <= colCount; c++)
            {
                var text = worksheet.Cell(r, c).GetString().Trim();
                if (!string.IsNullOrWhiteSpace(text))
                    empty = false;
                dict[headers[c - 1]] = string.IsNullOrWhiteSpace(text) ? null : text;
            }

            if (!empty)
                rows.Add(dict);
        }

        return rows;
    }
}