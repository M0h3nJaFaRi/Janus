namespace Janus.Application.Contracts.Assets;

public sealed record AssetDepreciationPeriodDto(
    Guid Id,
    int PeriodIndex,
    DateOnly PeriodEndOn,
    decimal OpeningBookValue,
    decimal DepreciationAmount,
    decimal ClosingBookValue);

public sealed record AssetDepreciationScheduleDto(
    Guid Id,
    DepreciationMethodApi Method,
    decimal DepreciableBasis,
    decimal SalvageValue,
    int LifeMonths,
    decimal DecliningBalanceMultiplier,
    DateOnly StartOn,
    IReadOnlyList<AssetDepreciationPeriodDto> Periods);

public sealed record AssetDepositInterestPlanDto(
    Guid Id,
    decimal AnnualNominalRate,
    byte AccrualDayOfMonth,
    ulong IncomeAccountId,
    DateOnly AccruesFrom,
    bool IsActive);