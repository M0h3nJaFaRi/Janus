using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerTransactions.ListLedgerTransactions;

public sealed record ListLedgerTransactionsQuery(Guid LedgerId) : IQuery<IReadOnlyList<LedgerTransactionDto>>;