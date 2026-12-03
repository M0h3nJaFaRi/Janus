using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed class CreateBudgetSavingsGoalCommandValidator : AbstractValidator<CreateBudgetSavingsGoalCommand>
{
    public CreateBudgetSavingsGoalCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.TargetAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SavedAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}