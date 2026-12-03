using FluentValidation;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed class CreateLedgerRecurringRuleCommandValidator : AbstractValidator<CreateLedgerRecurringRuleCommand>
{
    public CreateLedgerRecurringRuleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Interval).GreaterThan((ushort)0);
        RuleFor(x => x.PrimaryAccountId).GreaterThan(0ul);
        RuleFor(x => x.CounterAccountId).GreaterThan(0ul);
    }
}