using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ReceivedCheques;

public sealed record ListReceivedChequesQuery(Guid LedgerId) : IQuery<IReadOnlyList<ReceivedChequeDto>>;

public sealed record GetReceivedChequeQuery(Guid LedgerId, Guid ObligationId) : IQuery<ReceivedChequeDto>;