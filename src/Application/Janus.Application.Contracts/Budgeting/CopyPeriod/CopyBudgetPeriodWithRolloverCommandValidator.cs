using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.CopyPeriod;

public sealed class CopyBudgetPeriodWithRolloverCommandValidator : AbstractValidator<CopyBudgetPeriodWithRolloverCommand>
{
    public CopyBudgetPeriodWithRolloverCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.TargetPeriodId).NotEmpty();
        RuleFor(x => x.SourcePeriodId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}