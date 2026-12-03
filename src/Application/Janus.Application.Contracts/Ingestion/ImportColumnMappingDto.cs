namespace Janus.Application.Contracts.Ingestion;

/// <summary>
/// Column header names in the source file (ING-01).
/// </summary>
public sealed record ImportColumnMappingDto(
  string DateColumn,
  string AmountColumn,
  string MemoColumn,
  string? KindColumn,
  string? LiquidAccountCodeColumn,
  string? CategoryNameColumn);