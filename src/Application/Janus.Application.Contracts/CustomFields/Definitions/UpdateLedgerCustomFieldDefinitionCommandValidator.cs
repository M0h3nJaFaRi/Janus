using FluentValidation;

namespace Janus.Application.Contracts.CustomFields.Definitions;

public sealed class UpdateLedgerCustomFieldDefinitionCommandValidator
    : AbstractValidator<UpdateLedgerCustomFieldDefinitionCommand>
{
    public UpdateLedgerCustomFieldDefinitionCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.DefinitionId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}