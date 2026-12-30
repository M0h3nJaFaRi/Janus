using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Contracts.LedgerTransactions;

public sealed record LedgerTransactionDto(
  Guid Id,
  Guid LedgerId,
  LedgerTransactionKindApi Kind,
  Guid JournalEntryId,
  DateOnly OccurredOn,
  decimal Amount,
  string CurrencyCode,
  ulong PrimaryAccountId,
  ulong CounterAccountId,
  string? Memo,
  Guid? ProjectId);