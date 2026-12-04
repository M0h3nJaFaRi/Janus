using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.ReceivedCheques;

public sealed record DepositReceivedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<ReceivedChequeDto>;

public sealed record EndorseReceivedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<ReceivedChequeDto>;

public sealed record ReturnReceivedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<ReceivedChequeDto>;

public sealed record BounceReceivedChequeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<ReceivedChequeDto>;