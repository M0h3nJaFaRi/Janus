using FluentValidation;

namespace Janus.Application.Contracts.Ledgers.AddLedgerMember;

public sealed class AddLedgerMemberCommandValidator : AbstractValidator<AddLedgerMemberCommand>
{
    public AddLedgerMemberCommandValidator()
    {
        RuleFor(x => x.LedgerId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.IdempotencyId).NotEmpty();
        RuleFor(x => x.Role).IsInEnum();
    }
}