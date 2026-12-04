using FluentValidation;

namespace Janus.Application.Contracts.Reporting.BalanceSheet;

public sealed class GetBalanceSheetReportQueryValidator : AbstractValidator<GetBalanceSheetReportQuery>
{
    public GetBalanceSheetReportQueryValidator() => RuleFor(x => x.LedgerId).NotEmpty();
}