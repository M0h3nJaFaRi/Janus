using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record RecordCreditFeeCommand(
    Guid LedgerId,
    ulong LiabilityAccountId,
    ulong ExpenseAccountId,
    decimal Amount,
    string CurrencyCode,
    DateOnly OccurredOn,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionDto>;