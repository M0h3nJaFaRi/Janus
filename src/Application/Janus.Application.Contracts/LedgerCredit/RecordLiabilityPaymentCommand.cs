using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.LedgerTransactions;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record RecordLiabilityPaymentCommand(
    Guid LedgerId,
    ulong LiabilityAccountId,
    ulong LiquidAccountId,
    decimal Amount,
    string CurrencyCode,
    DateOnly OccurredOn,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<LedgerTransactionDto>;