using FluentValidation;

namespace Janus.Application.Contracts.Ledgers.UpdateLedger;

public sealed class UpdateLedgerCommandValidator : AbstractValidator<UpdateLedgerCommand>
{
    public UpdateLedgerCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.BaseCurrencyCode).MaximumLength(3).When(x => x.BaseCurrencyCode is not null);
    }
}