using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ChequeBooks;

public sealed record SpoilChequeLeafCommand(
    Guid LedgerId,
    Guid ChequeBookId,
    Guid ChequeLeafId,
    Guid IdempotencyId) : IIdempotentCommand<ChequeBookDto>;