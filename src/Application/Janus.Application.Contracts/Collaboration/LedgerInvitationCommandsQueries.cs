using Common.Application.Cqrs.Abstractions.Commands;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Ledgers;

namespace Janus.Application.Contracts.Collaboration;

public sealed record CreateLedgerInvitationCommand(
    Guid LedgerId,
    string InviteeEmail,
    LedgerMemberRoleApi Role,
    Guid IdempotencyId) : ICommand<LedgerInvitationDto>;

public sealed record RevokeLedgerInvitationCommand(
    Guid LedgerId,
    Guid InvitationId,
    Guid IdempotencyId) : ICommand<bool>;

public sealed record AcceptLedgerInvitationCommand(Guid InvitationId, Guid IdempotencyId)
    : ICommand<LedgerMemberDto>;

public sealed record ListLedgerInvitationsQuery(Guid LedgerId, string? StatusFilter = null)
    : IQuery<IReadOnlyList<LedgerInvitationDto>>;

public sealed record ListMyPendingInvitationsQuery() : IQuery<IReadOnlyList<LedgerInvitationDto>>;

public sealed record GetMyLedgerPermissionsQuery(Guid LedgerId) : IQuery<MyLedgerPermissionsDto>;