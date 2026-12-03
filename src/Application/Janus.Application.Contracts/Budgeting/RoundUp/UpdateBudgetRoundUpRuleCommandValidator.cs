using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.RoundUp;

public sealed class UpdateBudgetRoundUpRuleCommandValidator : AbstractValidator<UpdateBudgetRoundUpRuleCommand>
{
    public UpdateBudgetRoundUpRuleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.RoundUpIncrement).GreaterThan(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}