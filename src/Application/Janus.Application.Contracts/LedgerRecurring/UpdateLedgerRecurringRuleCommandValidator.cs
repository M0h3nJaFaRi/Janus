using FluentValidation;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed class UpdateLedgerRecurringRuleCommandValidator : AbstractValidator<UpdateLedgerRecurringRuleCommand>
{
    public UpdateLedgerRecurringRuleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.RuleId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Interval).GreaterThan((ushort)0);
    }
}