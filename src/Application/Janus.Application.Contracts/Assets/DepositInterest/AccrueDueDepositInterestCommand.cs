using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Assets.DepositInterest;

public sealed record AccrueDueDepositInterestCommand(DateOnly AsOfDate, Guid IdempotencyId)
    : IIdempotentCommand<AccrueDueDepositInterestResultDto>, IAllowAnonymous;

public sealed record AccrueDueDepositInterestResultDto(
    int PlansScanned,
    int AccrualsScheduled,
    int AccrualsPosted,
    int AccrualsSkipped);