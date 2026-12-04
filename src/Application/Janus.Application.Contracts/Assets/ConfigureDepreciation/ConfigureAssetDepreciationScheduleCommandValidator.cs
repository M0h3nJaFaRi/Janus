using FluentValidation;

namespace Janus.Application.Contracts.Assets.ConfigureDepreciation;

public sealed class ConfigureAssetDepreciationScheduleCommandValidator : AbstractValidator<ConfigureAssetDepreciationScheduleCommand>
{
    public ConfigureAssetDepreciationScheduleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.LifeMonths).GreaterThan(0);
        RuleFor(x => x.DepreciableBasis).GreaterThanOrEqualTo(x => x.SalvageValue);
        RuleFor(x => x.SalvageValue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DecliningBalanceMultiplier).GreaterThan(0)
            .When(x => x.Method == DepreciationMethodApi.DecliningBalance);
    }
}