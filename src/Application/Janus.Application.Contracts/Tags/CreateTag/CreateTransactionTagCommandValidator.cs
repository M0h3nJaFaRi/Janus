using FluentValidation;

namespace Janus.Application.Contracts.Tags.CreateTag;

public sealed class CreateTransactionTagCommandValidator : AbstractValidator<CreateTransactionTagCommand>
{
    public CreateTransactionTagCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(64);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}