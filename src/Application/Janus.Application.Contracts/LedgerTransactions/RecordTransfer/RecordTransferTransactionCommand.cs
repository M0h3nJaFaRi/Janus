using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerTransactions.RecordTransfer;

public sealed record RecordTransferTransactionCommand(
  Guid LedgerId,
  ulong FromAccountId,
  ulong ToAccountId,
  decimal Amount,
  string CurrencyCode,
  decimal? ExchangeRate,
  DateOnly OccurredOn,
  string? Memo,
  Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionDto>;