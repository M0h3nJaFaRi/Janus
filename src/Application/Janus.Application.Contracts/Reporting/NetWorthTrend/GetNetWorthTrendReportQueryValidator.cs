using FluentValidation;

namespace Janus.Application.Contracts.Reporting.NetWorthTrend;

public sealed class GetNetWorthTrendReportQueryValidator : AbstractValidator<GetNetWorthTrendReportQuery>
{
    private const int MaxTrendPoints = 60;

    public GetNetWorthTrendReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From)
            .WithMessage("End date must be on or after start date.");
        RuleFor(x => x)
            .Must(q => CountMonthSpan(q.From, q.To) <= MaxTrendPoints)
            .WithMessage($"Date range exceeds maximum of {MaxTrendPoints} trend points.");
    }

    private static int CountMonthSpan(DateOnly from, DateOnly to)
    {
        var months = 0;
        var cursor = new DateOnly(from.Year, from.Month, 1);
        var end = new DateOnly(to.Year, to.Month, 1);
        while (cursor <= end)
        {
            months++;
            cursor = cursor.AddMonths(1);
        }

        return months;
    }
}