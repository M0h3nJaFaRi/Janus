using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateChequeBook;

public sealed record CreateChequeBookCommand(
    Guid LedgerId,
    string Title,
    string SerialStart,
    int LeafCount,
    string? BankName,
    Guid IdempotencyId) : IIdempotentCommand<ChequeBookDto>;