using FluentValidation;

namespace Janus.Application.Contracts.Assets.RecordValuation;

public sealed class RecordAssetValuationCommandValidator : AbstractValidator<RecordAssetValuationCommand>
{
    public RecordAssetValuationCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AssetId).NotEmpty();
        RuleFor(x => x.MarketValue).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}