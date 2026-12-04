using FluentValidation;

namespace Janus.Application.Contracts.Obligations.PayInstallment;

public sealed class PayInstallmentCommandValidator : AbstractValidator<PayInstallmentCommand>
{
    public PayInstallmentCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.ObligationId).NotEmpty();
        RuleFor(x => x.InstallmentId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.LiquidAccountId).GreaterThan((ulong)0);
        RuleFor(x => x.Memo).MaximumLength(512);
    }
}