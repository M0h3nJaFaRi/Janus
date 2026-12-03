using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.GoalTemplates;

public sealed class CreateBudgetGoalTemplateCommandValidator : AbstractValidator<CreateBudgetGoalTemplateCommand>
{
    public CreateBudgetGoalTemplateCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.DefaultTargetAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}