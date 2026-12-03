using FluentValidation;

namespace Janus.Application.Contracts.LedgerTransactions.RecordTransfer;

public sealed class RecordTransferTransactionCommandValidator : AbstractValidator<RecordTransferTransactionCommand>
{
  public RecordTransferTransactionCommandValidator()
  {
    RuleFor(x => x.LedgerId).NotEmpty();
    RuleFor(x => x.FromAccountId).GreaterThan(0ul);
    RuleFor(x => x.ToAccountId).GreaterThan(0ul);
    RuleFor(x => x.Amount).GreaterThan(0m);
    RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
    RuleFor(x => x.IdempotencyId).NotEmpty();
    RuleFor(x => x.ExchangeRate).GreaterThan(0m).When(x => x.ExchangeRate is not null);
    RuleFor(x => x.Memo).MaximumLength(500).When(x => x.Memo is not null);
  }
}