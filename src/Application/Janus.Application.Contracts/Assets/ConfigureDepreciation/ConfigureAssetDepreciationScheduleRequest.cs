namespace Janus.Application.Contracts.Assets.ConfigureDepreciation;

public sealed record ConfigureAssetDepreciationScheduleRequest(
    DepreciationMethodApi Method,
    decimal DepreciableBasis,
    decimal SalvageValue,
    int LifeMonths,
    decimal DecliningBalanceMultiplier,
    DateOnly StartOn);