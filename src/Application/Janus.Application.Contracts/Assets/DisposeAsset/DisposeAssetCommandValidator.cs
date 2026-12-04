using FluentValidation;

namespace Janus.Application.Contracts.Assets.DisposeAsset;

public sealed class DisposeAssetCommandValidator : AbstractValidator<DisposeAssetCommand>
{
    public DisposeAssetCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.GrossProceeds).GreaterThanOrEqualTo(0);
        RuleFor(x => x.DisposalFees).GreaterThanOrEqualTo(0);
        RuleFor(x => x).Must(x => x.DisposalFees <= x.GrossProceeds)
            .WithMessage("Disposal fees cannot exceed gross proceeds.");
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}