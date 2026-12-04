using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.IssuedCheques;

public sealed record ListIssuedChequesQuery(Guid LedgerId) : IQuery<IReadOnlyList<IssuedChequeDto>>;

public sealed record GetIssuedChequeQuery(Guid LedgerId, Guid ObligationId) : IQuery<IssuedChequeDto>;