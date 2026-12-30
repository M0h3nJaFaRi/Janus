using FluentValidation;

namespace Janus.Application.Contracts.CustomReports;

public sealed class RunCustomReportQueryValidator : AbstractValidator<RunCustomReportQuery>
{
    public RunCustomReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.Spec).NotNull();
        RuleFor(x => x.Spec.Dimensions).NotEmpty().When(x => x.Spec is not null);
        RuleFor(x => x.Spec.Measures).NotEmpty().When(x => x.Spec is not null);
    }
}