using FluentValidation;

namespace Janus.Application.Contracts.LedgerRecurring;

public sealed class MaterializeDueRecurringTransactionsCommandValidator : AbstractValidator<MaterializeDueRecurringTransactionsCommand>
{
    public MaterializeDueRecurringTransactionsCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}