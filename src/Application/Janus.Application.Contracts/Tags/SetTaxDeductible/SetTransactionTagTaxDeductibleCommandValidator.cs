using FluentValidation;

namespace Janus.Application.Contracts.Tags.SetTaxDeductible;

public sealed class SetTransactionTagTaxDeductibleCommandValidator : AbstractValidator<SetTransactionTagTaxDeductibleCommand>
{
    public SetTransactionTagTaxDeductibleCommandValidator() => RuleFor(x => x.TagId).NotEmpty();
}