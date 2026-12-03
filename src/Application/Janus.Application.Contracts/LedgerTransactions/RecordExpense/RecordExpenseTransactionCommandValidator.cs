using FluentValidation;

namespace Janus.Application.Contracts.LedgerTransactions.RecordExpense;

public sealed class RecordExpenseTransactionCommandValidator : AbstractValidator<RecordExpenseTransactionCommand>
{
  public RecordExpenseTransactionCommandValidator()
  {
    RuleFor(x => x.LedgerId).NotEmpty();
    RuleFor(x => x.LiquidAccountId).GreaterThan(0ul);
    RuleFor(x => x.ExpenseAccountId).GreaterThan(0ul);
    RuleFor(x => x.Amount).GreaterThan(0m);
    RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
    RuleFor(x => x.IdempotencyId).NotEmpty();
    RuleFor(x => x.Memo).MaximumLength(500).When(x => x.Memo is not null);
  }
}