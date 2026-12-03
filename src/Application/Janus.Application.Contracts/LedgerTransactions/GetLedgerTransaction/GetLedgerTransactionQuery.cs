using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerTransactions.GetLedgerTransaction;

public sealed record GetLedgerTransactionQuery(Guid LedgerId, Guid TransactionId) : IQuery<LedgerTransactionDto>;