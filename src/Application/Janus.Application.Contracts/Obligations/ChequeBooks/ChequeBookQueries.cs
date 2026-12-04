using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ChequeBooks;

public sealed record ListChequeBooksQuery(Guid LedgerId) : IQuery<IReadOnlyList<ChequeBookDto>>;

public sealed record GetChequeBookQuery(Guid LedgerId, Guid ChequeBookId) : IQuery<ChequeBookDto>;