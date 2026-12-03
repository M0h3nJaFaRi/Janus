using FluentValidation;

namespace Janus.Application.Contracts.Reporting.Backup;

public sealed class GenerateLedgerEncryptedBackupCommandValidator : AbstractValidator<GenerateLedgerEncryptedBackupCommand>
{
    public GenerateLedgerEncryptedBackupCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}