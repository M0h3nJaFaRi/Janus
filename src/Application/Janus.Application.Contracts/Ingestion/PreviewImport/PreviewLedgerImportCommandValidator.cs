using FluentValidation;

namespace Janus.Application.Contracts.Ingestion.PreviewImport;

public sealed class PreviewLedgerImportCommandValidator : AbstractValidator<PreviewLedgerImportCommand>
{
    public PreviewLedgerImportCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.FileContent).NotEmpty();
        RuleFor(x => x.DefaultCurrencyCode).NotEmpty().Length(3);
        RuleFor(x => x.Mapping).NotNull();
        RuleFor(x => x.Mapping.DateColumn).NotEmpty();
        RuleFor(x => x.Mapping.AmountColumn).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}