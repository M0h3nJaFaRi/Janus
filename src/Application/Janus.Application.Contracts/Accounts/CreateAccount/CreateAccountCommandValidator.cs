using FluentValidation;

namespace Janus.Application.Contracts.Accounts.CreateAccount;

public sealed class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
  public CreateAccountCommandValidator()
  {
    RuleFor(x => x.LedgerId).NotEmpty();
    RuleFor(x => x.Name).NotEmpty().MaximumLength(128);
    RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
    RuleFor(x => x.Code).MaximumLength(64).When(x => x.Code is not null);
    RuleFor(x => x.IdempotencyId).NotEmpty();
    RuleFor(x => x.LiquidKind).NotNull().When(x => x.Type == Enums.AccountTypeApi.Asset);
    RuleFor(x => x.LiquidKind).Null().When(x => x.Type != Enums.AccountTypeApi.Asset);
  }
}