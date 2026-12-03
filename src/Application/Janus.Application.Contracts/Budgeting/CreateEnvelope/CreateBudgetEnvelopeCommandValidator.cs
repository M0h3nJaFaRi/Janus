using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.CreateEnvelope;

public sealed class CreateBudgetEnvelopeCommandValidator : AbstractValidator<CreateBudgetEnvelopeCommand>
{
    public CreateBudgetEnvelopeCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}