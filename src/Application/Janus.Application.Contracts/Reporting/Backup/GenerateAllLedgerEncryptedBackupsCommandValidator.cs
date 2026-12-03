using FluentValidation;

namespace Janus.Application.Contracts.Reporting.Backup;

public sealed class GenerateAllLedgerEncryptedBackupsCommandValidator : AbstractValidator<GenerateAllLedgerEncryptedBackupsCommand>
{
    public GenerateAllLedgerEncryptedBackupsCommandValidator()
    {
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}