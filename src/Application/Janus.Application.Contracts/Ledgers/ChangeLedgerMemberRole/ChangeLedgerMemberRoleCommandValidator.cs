using FluentValidation;

namespace Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole;

public sealed class ChangeLedgerMemberRoleCommandValidator : AbstractValidator<ChangeLedgerMemberRoleCommand>
{
    public ChangeLedgerMemberRoleCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Role).IsInEnum();
    }
}