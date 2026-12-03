using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed class AdjustBudgetSavingsGoalSavedCommandValidator : AbstractValidator<AdjustBudgetSavingsGoalSavedCommand>
{
    public AdjustBudgetSavingsGoalSavedCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.GoalId).NotEmpty();
        RuleFor(x => x.SavedAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}