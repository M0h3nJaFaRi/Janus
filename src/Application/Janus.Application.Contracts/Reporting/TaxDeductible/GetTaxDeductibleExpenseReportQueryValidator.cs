using FluentValidation;

namespace Janus.Application.Contracts.Reporting.TaxDeductible;

public sealed class GetTaxDeductibleExpenseReportQueryValidator : AbstractValidator<GetTaxDeductibleExpenseReportQuery>
{
    public GetTaxDeductibleExpenseReportQueryValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From);
    }
}