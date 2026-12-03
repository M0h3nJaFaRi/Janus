using FluentValidation;

namespace Janus.Application.Contracts.Categories.CreateCategory;

public sealed class CreateTransactionCategoryCommandValidator : AbstractValidator<CreateTransactionCategoryCommand>
{
    public CreateTransactionCategoryCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}