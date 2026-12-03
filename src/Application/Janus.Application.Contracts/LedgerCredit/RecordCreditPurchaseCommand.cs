using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.LedgerCredit;

public sealed record RecordCreditPurchaseCommand(
    Guid LedgerId,
    ulong LiabilityAccountId,
    ulong ExpenseAccountId,
    decimal Amount,
    string CurrencyCode,
    DateOnly OccurredOn,
    string? Memo,
    Guid? CategoryId,
    Guid IdempotencyId) : IIdempotentCommand<CreditPurchaseResultDto>;