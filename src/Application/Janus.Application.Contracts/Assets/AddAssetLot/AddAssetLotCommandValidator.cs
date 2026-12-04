using FluentValidation;

namespace Janus.Application.Contracts.Assets.AddAssetLot;

public sealed class AddAssetLotCommandValidator : AbstractValidator<AddAssetLotCommand>
{
    public AddAssetLotCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0);
        RuleFor(x => x.AcquisitionFees).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}