using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateInsurancePolicy;

public sealed class CreateInsurancePolicyCommandValidator : AbstractValidator<CreateInsurancePolicyCommand>
{
    public CreateInsurancePolicyCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).Length(3);
        RuleFor(x => x.InsurerName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.PolicyNumber).NotEmpty().MaximumLength(64);
        RuleFor(x => x.PremiumAmount).GreaterThan(0);
    }
}