using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreatePromissoryNote;

public sealed class CreatePromissoryNoteCommandValidator : AbstractValidator<CreatePromissoryNoteCommand>
{
    public CreatePromissoryNoteCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.CounterpartyName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Direction).Must(d => d is 0 or 1);
    }
}