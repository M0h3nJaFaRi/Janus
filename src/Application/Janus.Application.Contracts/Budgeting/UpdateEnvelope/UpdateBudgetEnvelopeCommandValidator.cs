using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.UpdateEnvelope;

public sealed class UpdateBudgetEnvelopeCommandValidator : AbstractValidator<UpdateBudgetEnvelopeCommand>
{
    public UpdateBudgetEnvelopeCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.EnvelopeId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}