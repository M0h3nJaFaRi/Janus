using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Contracts.Ingestion;

public sealed record ImportRowPreviewDto(
  int RowNumber,
  string ContentHash,
  LedgerTransactionKindApi? Kind,
  decimal? Amount,
  string? CurrencyCode,
  DateOnly? OccurredOn,
  string? Memo,
  string? LiquidAccountCode,
  string? CategoryName,
  bool WillSkipAsDuplicate,
  IReadOnlyList<string> Errors);