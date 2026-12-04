using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateIssuedCheque;

public sealed record CreateIssuedChequeCommand(
    Guid LedgerId,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    DateOnly DueOn,
    decimal Amount,
    string? SayadId,
    string? BankName,
    string? ChequeNumber,
    Guid? ChequeBookId,
    Guid? ChequeLeafId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<IssuedChequeDto>;