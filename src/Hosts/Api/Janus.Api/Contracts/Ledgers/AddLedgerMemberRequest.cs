using Janus.Application.Contracts.Ledgers;

namespace Janus.Api.Contracts.Ledgers;

/// <summary>
/// Body for <c>POST /ledgers/{ledgerId}/members</c>.
/// </summary>
public sealed record AddLedgerMemberRequest(Guid UserId, LedgerMemberRoleApi Role);