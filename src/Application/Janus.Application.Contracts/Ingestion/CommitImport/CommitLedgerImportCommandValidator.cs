using FluentValidation;

namespace Janus.Application.Contracts.Ingestion.CommitImport;

public sealed class CommitLedgerImportCommandValidator : AbstractValidator<CommitLedgerImportCommand>
{
    public CommitLedgerImportCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.FileContent).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.DefaultCurrencyCode).Length(3);
    }
}