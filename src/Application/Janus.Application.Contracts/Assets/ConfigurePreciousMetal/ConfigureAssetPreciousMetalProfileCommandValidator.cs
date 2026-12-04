using FluentValidation;

namespace Janus.Application.Contracts.Assets.ConfigurePreciousMetal;

public sealed class ConfigureAssetPreciousMetalProfileCommandValidator : AbstractValidator<ConfigureAssetPreciousMetalProfileCommand>
{
    public ConfigureAssetPreciousMetalProfileCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.WeightGrams).GreaterThan(0);
        RuleFor(x => x.PurityKarat).GreaterThan(0).LessThanOrEqualTo(24);
        RuleFor(x => x.MakingChargeAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TaxAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CoinDenomination).NotEmpty().MaximumLength(64).When(x => x.CoinDenomination is not null);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}