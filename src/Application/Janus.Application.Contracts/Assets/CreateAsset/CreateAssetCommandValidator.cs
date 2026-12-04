using FluentValidation;

namespace Janus.Application.Contracts.Assets.CreateAsset;

public sealed class CreateAssetCommandValidator : AbstractValidator<CreateAssetCommand>
{
    public CreateAssetCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AcquisitionFees).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.PreciousMetalProfile)
            .NotNull()
            .When(x => x.Kind is AssetKindApi.Gold or AssetKindApi.Coin);
        RuleFor(x => x.PreciousMetalProfile!.WeightGrams)
            .Equal(x => x.Quantity)
            .When(x => x.PreciousMetalProfile is not null
                && x.Kind is AssetKindApi.Gold or AssetKindApi.Coin);
        RuleFor(x => x.PreciousMetalProfile!.CoinDenomination)
            .NotEmpty()
            .When(x => x.Kind == AssetKindApi.Coin && x.PreciousMetalProfile is not null);
    }
}