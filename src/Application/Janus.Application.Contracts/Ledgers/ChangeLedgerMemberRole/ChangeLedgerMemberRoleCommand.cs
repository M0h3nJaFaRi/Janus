using Common.Application.Cqrs.Abstractions.Commands;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Ledgers.ChangeLedgerMemberRole;

public sealed record ChangeLedgerMemberRoleCommand(
    Guid LedgerId,
    Guid MemberId,
    LedgerMemberRoleApi Role,
    Guid IdempotencyId) : IIdempotentCommand<LedgerMemberDto>;