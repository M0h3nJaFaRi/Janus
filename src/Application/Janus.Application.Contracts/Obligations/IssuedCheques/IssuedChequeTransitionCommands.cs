using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.IssuedCheques;

public sealed record IssueIssuedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<IssuedChequeDto>;

public sealed record PresentIssuedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<IssuedChequeDto>;

public sealed record BounceIssuedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<IssuedChequeDto>;

public sealed record CancelIssuedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<IssuedChequeDto>;