using FluentValidation;

namespace Janus.Application.Contracts.Reporting.PeriodComparison;

public sealed class GetBudgetPeriodComparisonReportQueryValidator : AbstractValidator<GetBudgetPeriodComparisonReportQuery>
{
    public const int MaxPeriodCount = 24;

    public GetBudgetPeriodComparisonReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.PeriodIds)
            .NotEmpty()
            .Must(ids => ids.Count is >= 2 and <= MaxPeriodCount)
            .WithMessage($"Provide between 2 and {MaxPeriodCount} distinct budget period ids.");
        RuleFor(x => x.PeriodIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Period ids must be distinct.");
        RuleFor(x => x.CurrencyCode)
            .MaximumLength(3)
            .When(x => !string.IsNullOrWhiteSpace(x.CurrencyCode));
    }
}