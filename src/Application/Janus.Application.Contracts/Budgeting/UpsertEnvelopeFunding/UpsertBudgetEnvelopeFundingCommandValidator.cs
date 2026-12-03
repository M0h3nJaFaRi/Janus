using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.UpsertEnvelopeFunding;

public sealed class UpsertBudgetEnvelopeFundingCommandValidator : AbstractValidator<UpsertBudgetEnvelopeFundingCommand>
{
    public UpsertBudgetEnvelopeFundingCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.PeriodId).NotEmpty();
        RuleFor(x => x.EnvelopeId).NotEmpty();
        RuleFor(x => x.AssignedAmount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}