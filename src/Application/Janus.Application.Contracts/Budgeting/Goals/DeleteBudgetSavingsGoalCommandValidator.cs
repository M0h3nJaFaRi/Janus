using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.Goals;

public sealed class DeleteBudgetSavingsGoalCommandValidator : AbstractValidator<DeleteBudgetSavingsGoalCommand>
{
    public DeleteBudgetSavingsGoalCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.GoalId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}