using Common.Application.Cqrs.Abstractions.Commands;

namespace Janus.Application.Contracts.Ledgers.Commands;

public sealed record CreateLedgerCommand(
    string Name,
    string? BaseCurrencyCode,
    string IdempotencyKey) : IIdempotentCommand<LedgerDto>;

public sealed record UpdateLedgerCommand(
    Guid LedgerId,
    string Name,
    string? BaseCurrencyCode,
    string IdempotencyKey) : IIdempotentCommand<LedgerDto>;

public sealed record AddLedgerMemberCommand(
    Guid LedgerId,
    Guid UserId,
    LedgerMemberRoleApi Role,
    string IdempotencyKey) : IIdempotentCommand<LedgerMemberDto>;

public sealed record ChangeLedgerMemberRoleCommand(
    Guid LedgerId,
    Guid MemberId,
    LedgerMemberRoleApi Role,
    string IdempotencyKey) : IIdempotentCommand<LedgerMemberDto>;

public sealed record RemoveLedgerMemberCommand(
    Guid LedgerId,
    Guid MemberId,
    string IdempotencyKey) : IIdempotentCommand<bool>;