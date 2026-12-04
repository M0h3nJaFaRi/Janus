using FluentValidation;

namespace Janus.Application.Contracts.Assets.DepositInterest;

public sealed class AccrueDueDepositInterestCommandValidator : AbstractValidator<AccrueDueDepositInterestCommand>
{
    public AccrueDueDepositInterestCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}