using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.InsurancePolicies;

public sealed record ListInsurancePoliciesQuery(Guid LedgerId) : IQuery<IReadOnlyList<InsurancePolicyDto>>;

public sealed record GetInsurancePolicyQuery(Guid LedgerId, Guid ObligationId) : IQuery<InsurancePolicyDto>;

public sealed record MarkInsurancePremiumDueCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<InsurancePolicyDto>;

public sealed record LapseInsurancePolicyRequest(DateOnly LapsedOn);

public sealed record LapseInsurancePolicyCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly LapsedOn,
    Guid IdempotencyId) : IIdempotentCommand<InsurancePolicyDto>;

public sealed record ExpireInsurancePolicyRequest(DateOnly ExpiredOn);

public sealed record ExpireInsurancePolicyCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly ExpiredOn,
    Guid IdempotencyId) : IIdempotentCommand<InsurancePolicyDto>;

public sealed record CancelInsurancePolicyCommand(Guid LedgerId, Guid ObligationId, Guid IdempotencyId)
    : IIdempotentCommand<InsurancePolicyDto>;

public sealed record PayInsurancePremiumCommand(
    Guid LedgerId,
    Guid ObligationId,
    DateOnly PaidOn,
    ulong LiquidAccountId,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<PayObligationResultDto>;