using FluentValidation;

namespace Janus.Application.Contracts.LedgerTransactions.Classification.SetClassification;

public sealed class SetLedgerTransactionClassificationCommandValidator : AbstractValidator<SetLedgerTransactionClassificationCommand>
{
    public SetLedgerTransactionClassificationCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.LedgerTransactionId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Splits).NotEmpty();
        RuleForEach(x => x.Splits).ChildRules(s =>
        {
            s.RuleFor(l => l.CategoryId).NotEmpty();
            s.RuleFor(l => l.Amount).GreaterThan(0);
        });
        RuleFor(x => x.TagIds).NotNull();
    }
}