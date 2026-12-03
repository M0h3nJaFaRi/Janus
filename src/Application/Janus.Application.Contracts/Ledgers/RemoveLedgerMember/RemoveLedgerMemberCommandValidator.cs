using FluentValidation;

namespace Janus.Application.Contracts.Ledgers.RemoveLedgerMember;

public sealed class RemoveLedgerMemberCommandValidator : AbstractValidator<RemoveLedgerMemberCommand>
{
    public RemoveLedgerMemberCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.MemberId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
    }
}