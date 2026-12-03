using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.AddLedgerMember;

public sealed record AddLedgerMemberCommand(
    Guid LedgerId,
    Guid UserId,
    LedgerMemberRoleApi Role,
    Guid IdempotencyId) : IIdempotentCommand<LedgerMemberDto>;