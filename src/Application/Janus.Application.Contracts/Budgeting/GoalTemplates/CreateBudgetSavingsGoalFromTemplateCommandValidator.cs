using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.GoalTemplates;

public sealed class CreateBudgetSavingsGoalFromTemplateCommandValidator : AbstractValidator<CreateBudgetSavingsGoalFromTemplateCommand>
{
    public CreateBudgetSavingsGoalFromTemplateCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.TemplateId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.NameOverride).MaximumLength(128).When(x => x.NameOverride is not null);
    }
}