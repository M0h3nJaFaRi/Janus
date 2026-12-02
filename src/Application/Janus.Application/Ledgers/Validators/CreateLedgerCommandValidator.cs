using FluentValidation;
using Janus.Application.Contracts.Ledgers.Commands;

namespace Janus.Application.Ledgers.Validators;

internal sealed class CreateLedgerCommandValidator : AbstractValidator<CreateLedgerCommand>
{
    public CreateLedgerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IdempotencyKey).NotEmpty().MaximumLength(128);
        RuleFor(x => x.BaseCurrencyCode).MaximumLength(3).When(x => x.BaseCurrencyCode is not null);
    }
}