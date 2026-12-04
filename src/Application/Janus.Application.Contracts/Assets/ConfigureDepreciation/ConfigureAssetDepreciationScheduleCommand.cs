using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Assets.ConfigureDepreciation;

public sealed record ConfigureAssetDepreciationScheduleCommand(
    Guid LedgerId,
    Guid AssetId,
    DepreciationMethodApi Method,
    decimal DepreciableBasis,
    decimal SalvageValue,
    int LifeMonths,
    decimal DecliningBalanceMultiplier,
    DateOnly StartOn,
    Guid IdempotencyId) : IIdempotentCommand<AssetDto>;