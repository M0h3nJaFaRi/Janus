using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateBankGuarantee;

public sealed class CreateBankGuaranteeCommandValidator : AbstractValidator<CreateBankGuaranteeCommand>
{
    public CreateBankGuaranteeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.BeneficiaryName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IssuingBankName).NotEmpty().MaximumLength(128);
    }
}