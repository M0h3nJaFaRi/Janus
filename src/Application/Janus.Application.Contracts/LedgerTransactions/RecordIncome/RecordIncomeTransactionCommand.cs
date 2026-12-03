using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerTransactions.RecordIncome;

public sealed record RecordIncomeTransactionCommand(
  Guid LedgerId,
  ulong LiquidAccountId,
  ulong IncomeAccountId,
  decimal Amount,
  string CurrencyCode,
  DateOnly OccurredOn,
  string? Memo,
  Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionDto>;