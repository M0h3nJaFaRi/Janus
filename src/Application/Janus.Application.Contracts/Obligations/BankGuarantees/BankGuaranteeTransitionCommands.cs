using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.BankGuarantees;

public sealed record ActivateBankGuaranteeCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<BankGuaranteeDto>;

public sealed record ExpireBankGuaranteeRequest(DateOnly ExpiredOn);

public sealed record ExpireBankGuaranteeCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ExpiredOn,
    Guid IdempotencyId) : IIdempotentCommand<BankGuaranteeDto>;

public sealed record ReleaseBankGuaranteeRequest(DateOnly ReleasedOn);

public sealed record ReleaseBankGuaranteeCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ReleasedOn,
    Guid IdempotencyId) : IIdempotentCommand<BankGuaranteeDto>;