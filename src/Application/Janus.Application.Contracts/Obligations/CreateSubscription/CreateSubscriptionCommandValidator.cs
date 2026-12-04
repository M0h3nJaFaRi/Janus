using FluentValidation;

namespace Janus.Application.Contracts.Obligations.CreateSubscription;

public sealed class CreateSubscriptionCommandValidator : AbstractValidator<CreateSubscriptionCommand>
{
    public CreateSubscriptionCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.CurrencyCode).Length(3);
        RuleFor(x => x.ProviderName).NotEmpty().MaximumLength(128);
        RuleFor(x => x.BillingIntervalDays).GreaterThan((ushort)0);
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}