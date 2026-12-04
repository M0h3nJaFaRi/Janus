using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Obligations;

namespace Janus.Application.Contracts.Obligations.CreateInsurancePolicy;

public sealed record CreateInsurancePolicyCommand(
    Guid LedgerId,
    string Title,
    ulong ObligationAccountId,
    string CurrencyCode,
    string InsurerName,
    string PolicyNumber,
    DateOnly CoverageEndsOn,
    DateOnly PremiumDueOn,
    decimal PremiumAmount,
    string? Memo,
    Guid IdempotencyId) : IIdempotentCommand<InsurancePolicyDto>;