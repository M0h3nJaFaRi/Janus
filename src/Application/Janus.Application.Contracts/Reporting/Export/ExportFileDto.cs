namespace Janus.Application.Contracts.Reporting.Export;

public sealed record ExportFileDto(
    string FileName,
    string ContentType,
    byte[] Content);