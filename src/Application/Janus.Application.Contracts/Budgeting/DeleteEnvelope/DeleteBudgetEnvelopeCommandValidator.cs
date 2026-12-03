using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.DeleteEnvelope;

public sealed class DeleteBudgetEnvelopeCommandValidator : AbstractValidator<DeleteBudgetEnvelopeCommand>
{
    public DeleteBudgetEnvelopeCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.EnvelopeId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}