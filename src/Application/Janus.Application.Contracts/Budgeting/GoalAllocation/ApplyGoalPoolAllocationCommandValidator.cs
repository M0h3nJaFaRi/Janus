using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.GoalAllocation;

public sealed class ApplyGoalPoolAllocationCommandValidator : AbstractValidator<ApplyGoalPoolAllocationCommand>
{
    public ApplyGoalPoolAllocationCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.PeriodId).NotEmpty();
        RuleFor(x => x.PoolAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}