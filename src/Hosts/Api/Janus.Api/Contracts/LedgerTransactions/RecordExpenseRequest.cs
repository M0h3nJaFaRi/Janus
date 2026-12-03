namespace Janus.Api.Contracts.LedgerTransactions;

public sealed record RecordExpenseRequest(
  ulong LiquidAccountId,
  ulong ExpenseAccountId,
  decimal Amount,
  string CurrencyCode,
  DateOnly OccurredOn,
  string? Memo);