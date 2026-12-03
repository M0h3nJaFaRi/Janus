namespace Janus.Api.Contracts.LedgerTransactions;

public sealed record RecordTransferRequest(
  ulong FromAccountId,
  ulong ToAccountId,
  decimal Amount,
  string CurrencyCode,
  decimal? ExchangeRate,
  DateOnly OccurredOn,
  string? Memo);