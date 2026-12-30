using FluentValidation;

namespace Janus.Application.Contracts.CustomFields.Values;

public sealed class UpsertLedgerCustomFieldValueCommandValidator
    : AbstractValidator<UpsertLedgerCustomFieldValueCommand>
{
    public UpsertLedgerCustomFieldValueCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.DefinitionId).NotEmpty();
        RuleFor(x => x.LedgerTransactionId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Value).NotNull();
    }
}