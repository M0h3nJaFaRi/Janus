namespace Janus.Application.Contracts.LedgerTransactions.Classification;

public sealed record LedgerTransactionClassificationDto(
  Guid LedgerTransactionId,
  IReadOnlyList<LedgerTransactionCategorySplitDto> Splits,
  IReadOnlyList<Guid> TagIds);