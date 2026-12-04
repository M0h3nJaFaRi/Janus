using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateInstallmentPlan;

public sealed class CreateInstallmentPlanCommandValidator : AbstractValidator<CreateInstallmentPlanCommand>
{
    public CreateInstallmentPlanCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.Memo).MaximumLength(512);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.ObligationAccountId).GreaterThan((ulong)0);
        RuleFor(x => x.Schedule).NotEmpty().Must(s => s.Count <= 600);
        RuleForEach(x => x.Schedule).ChildRules(line =>
        {
            line.RuleFor(l => l.Amount).GreaterThan(0m);
        });
    }
}