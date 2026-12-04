using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Assets.ConfigureDepositInterest;

public sealed record ConfigureAssetDepositInterestPlanCommand(
    Guid LedgerId,
    Guid AssetId,
    decimal AnnualNominalRate,
    byte AccrualDayOfMonth,
    ulong IncomeAccountId,
    DateOnly AccruesFrom,
    bool IsActive,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;