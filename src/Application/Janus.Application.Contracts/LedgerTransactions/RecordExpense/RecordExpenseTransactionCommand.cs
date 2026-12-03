using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerTransactions.RecordExpense;

public sealed record RecordExpenseTransactionCommand(
  Guid LedgerId,
  ulong LiquidAccountId,
  ulong ExpenseAccountId,
  decimal Amount,
  string CurrencyCode,
  DateOnly OccurredOn,
  string? Memo,
  Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionDto>;