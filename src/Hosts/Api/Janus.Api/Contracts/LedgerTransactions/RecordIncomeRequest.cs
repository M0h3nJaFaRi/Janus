namespace Janus.Api.Contracts.LedgerTransactions;

public sealed record RecordIncomeRequest(
  ulong LiquidAccountId,
  ulong IncomeAccountId,
  decimal Amount,
  string CurrencyCode,
  DateOnly OccurredOn,
  string? Memo);