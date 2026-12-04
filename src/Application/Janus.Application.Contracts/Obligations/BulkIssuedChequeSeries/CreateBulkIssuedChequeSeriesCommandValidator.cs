using FluentValidation;

namespace Janus.Application.Contracts.Obligations.BulkIssuedChequeSeries;

public sealed class CreateBulkIssuedChequeSeriesCommandValidator : AbstractValidator<CreateBulkIssuedChequeSeriesCommand>
{
    public CreateBulkIssuedChequeSeriesCommandValidator()
    {
        RuleFor(x => x.TitlePrefix).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Amount).GreaterThan(0m);
        RuleFor(x => x.Count).InclusiveBetween(1, 500);
        RuleFor(x => x.IntervalDays).GreaterThan(0);
        RuleFor(x => x.Memo).MaximumLength(512);
    }
}