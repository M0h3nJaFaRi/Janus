using Janus.Application.Contracts.Ledgers;

namespace Janus.Api.Contracts.Ledgers;

/// <summary>
/// Body for <c>PATCH /ledgers/{ledgerId}/members/{memberId}</c>.
/// </summary>
public sealed record ChangeLedgerMemberRoleRequest(LedgerMemberRoleApi Role);