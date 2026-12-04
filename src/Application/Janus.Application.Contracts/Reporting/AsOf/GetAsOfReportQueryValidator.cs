using FluentValidation;

namespace Janus.Application.Contracts.Reporting.AsOf;

public sealed class GetAsOfReportQueryValidator : AbstractValidator<GetAsOfReportQuery>
{
    public GetAsOfReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.AsOfOn).NotEmpty();
    }
}