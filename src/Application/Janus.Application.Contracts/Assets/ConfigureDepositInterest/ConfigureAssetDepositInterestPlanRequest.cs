namespace Janus.Application.Contracts.Assets.ConfigureDepositInterest;

public sealed record ConfigureAssetDepositInterestPlanRequest(
    decimal AnnualNominalRate,
    byte AccrualDayOfMonth,
    ulong IncomeAccountId,
    DateOnly AccruesFrom,
    bool IsActive);