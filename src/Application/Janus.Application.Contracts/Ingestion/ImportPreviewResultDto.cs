namespace Janus.Application.Contracts.Ingestion;

public sealed record ImportPreviewResultDto(
  int TotalRows,
  int ValidRows,
  int ErrorRows,
  int DuplicateRows,
  IReadOnlyList<ImportRowPreviewDto> Rows);