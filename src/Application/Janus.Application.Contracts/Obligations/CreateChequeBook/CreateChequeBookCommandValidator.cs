using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateChequeBook;

public sealed class CreateChequeBookCommandValidator : AbstractValidator<CreateChequeBookCommand>
{
    public CreateChequeBookCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.SerialStart).NotEmpty().MaximumLength(32);
        RuleFor(x => x.LeafCount).InclusiveBetween(1, 500);
        RuleFor(x => x.BankName).MaximumLength(128);
    }
}