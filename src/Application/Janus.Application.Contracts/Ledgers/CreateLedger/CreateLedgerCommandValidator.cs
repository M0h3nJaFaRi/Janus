using FluentValidation;

namespace Janus.Application.Contracts.Ledgers.CreateLedger;

public sealed class CreateLedgerCommandValidator : AbstractValidator<CreateLedgerCommand>
{
    public CreateLedgerCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.BaseCurrencyCode).MaximumLength(3).When(x => x.BaseCurrencyCode is not null);
    }
}