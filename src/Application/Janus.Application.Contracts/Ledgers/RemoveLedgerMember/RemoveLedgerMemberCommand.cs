using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Ledgers.RemoveLedgerMember;

public sealed record RemoveLedgerMemberCommand(
    Guid LedgerId,
    Guid MemberId,
    Guid IdempotencyId) : IIdempotentCommand<bool>;