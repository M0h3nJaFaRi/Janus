using FluentValidation;

namespace Janus.Application.Contracts.Budgeting.EmergencyFund;

public sealed class ConfigureEmergencyFundCommandValidator : AbstractValidator<ConfigureEmergencyFundCommand>
{
    public ConfigureEmergencyFundCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.MonthlyBaseline).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TargetMonths).GreaterThan(0);
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}