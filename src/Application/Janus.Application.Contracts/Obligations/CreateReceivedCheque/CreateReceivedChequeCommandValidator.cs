using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateReceivedCheque;

public sealed class CreateReceivedChequeCommandValidator : AbstractValidator<CreateReceivedChequeCommand>
{
    public CreateReceivedChequeCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.ObligationAccountId).GreaterThan((ulong)0);
    }
}