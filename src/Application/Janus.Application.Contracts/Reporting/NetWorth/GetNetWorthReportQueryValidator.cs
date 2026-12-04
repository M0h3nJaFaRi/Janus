using FluentValidation;

namespace Janus.Application.Contracts.Reporting.NetWorth;

public sealed class GetNetWorthReportQueryValidator : AbstractValidator<GetNetWorthReportQuery>
{
    public GetNetWorthReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
    }
}