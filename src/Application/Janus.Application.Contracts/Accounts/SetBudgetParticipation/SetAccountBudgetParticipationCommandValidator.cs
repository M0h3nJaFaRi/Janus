using FluentValidation;

namespace Janus.Application.Contracts.Accounts.SetBudgetParticipation;

public sealed class SetAccountBudgetParticipationCommandValidator : AbstractValidator<SetAccountBudgetParticipationCommand>
{
    public SetAccountBudgetParticipationCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AccountId).GreaterThan(0ul);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}