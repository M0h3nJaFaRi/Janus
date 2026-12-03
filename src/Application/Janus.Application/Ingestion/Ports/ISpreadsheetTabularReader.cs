using Janus.Application.Contracts.Ingestion.Enums;

namespace Janus.Application.Ingestion.Ports;

/// <summary>
/// Reads spreadsheet rows as string dictionaries keyed by column header.
/// </summary>
public interface ISpreadsheetTabularReader
{
    IReadOnlyList<IReadOnlyDictionary<string, string?>> ReadRows(
        Stream stream,
        ImportFileFormatApi format,
        bool firstRowIsHeader = true);
}