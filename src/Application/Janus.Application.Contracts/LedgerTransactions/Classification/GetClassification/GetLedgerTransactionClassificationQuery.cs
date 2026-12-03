using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.LedgerTransactions.Classification;

namespace Janus.Application.Contracts.LedgerTransactions.Classification.GetClassification;

public sealed record GetLedgerTransactionClassificationQuery(
  Guid LedgerId,
  Guid LedgerTransactionId) : IQuery<LedgerTransactionClassificationDto>;