using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateIssuedCheque;

public sealed class CreateIssuedChequeCommandValidator : AbstractValidator<CreateIssuedChequeCommand>
{
    public CreateIssuedChequeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ObligationAccountId).GreaterThan((ulong)0);
    }
}