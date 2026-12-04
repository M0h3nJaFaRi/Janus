using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateUtilityBill;

public sealed class CreateUtilityBillCommandValidator : AbstractValidator<CreateUtilityBillCommand>
{
    public CreateUtilityBillCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).Length(3);
        RuleFor(x => x.ProviderName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.BillId).NotEmpty().MaximumLength(32);
        RuleFor(x => x.PaymentId).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}