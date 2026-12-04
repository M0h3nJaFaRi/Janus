using FluentValidation;

namespace Janus.Application.Contracts.Assets.ConfigureDepositInterest;

public sealed class ConfigureAssetDepositInterestPlanCommandValidator : AbstractValidator<ConfigureAssetDepositInterestPlanCommand>
{
    public ConfigureAssetDepositInterestPlanCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.AnnualNominalRate).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AccrualDayOfMonth).InclusiveBetween((byte)1, (byte)28);
        RuleFor(x => x.IncomeAccountId).GreaterThan((ulong)0);
    }
}