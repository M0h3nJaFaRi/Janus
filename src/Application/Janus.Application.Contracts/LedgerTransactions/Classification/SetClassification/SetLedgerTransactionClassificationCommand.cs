using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions.Classification;

namespace Janus.Application.Contracts.LedgerTransactions.Classification.SetClassification;

public sealed record SetLedgerTransactionClassificationCommand(
  Guid LedgerId,
  Guid LedgerTransactionId,
  IReadOnlyList<LedgerTransactionCategorySplitDto> Splits,
  IReadOnlyList<Guid> TagIds,
  Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionClassificationDto>;