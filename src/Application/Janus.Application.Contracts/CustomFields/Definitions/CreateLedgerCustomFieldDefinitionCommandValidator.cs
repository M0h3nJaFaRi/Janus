using FluentValidation;
using Janus.Application.Contracts.CustomFields.Enums;

namespace Janus.Application.Contracts.CustomFields.Definitions;

public sealed class CreateLedgerCustomFieldDefinitionCommandValidator
    : AbstractValidator<CreateLedgerCustomFieldDefinitionCommand>
{
    public CreateLedgerCustomFieldDefinitionCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.ValueType).IsInEnum();
        RuleFor(x => x.AppliesTo).IsInEnum();
        RuleFor(x => x.SelectOptions)
            .NotEmpty()
            .When(x => x.ValueType == CustomFieldValueTypeApi.SingleSelect);
    }
}