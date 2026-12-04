using FluentValidation;

namespace Janus.Application.Contracts.Reporting.AssetProfitLoss;

public sealed class GetAssetProfitLossReportQueryValidator : AbstractValidator<GetAssetProfitLossReportQuery>
{
    public GetAssetProfitLossReportQueryValidator() => RuleFor(x => x.LedgerId).NotEmpty();
}