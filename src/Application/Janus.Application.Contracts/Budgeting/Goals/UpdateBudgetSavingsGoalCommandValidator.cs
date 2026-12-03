using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed class UpdateBudgetSavingsGoalCommandValidator : AbstractValidator<UpdateBudgetSavingsGoalCommand>
{
    public UpdateBudgetSavingsGoalCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.GoalId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.TargetAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}