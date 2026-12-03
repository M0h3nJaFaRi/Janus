namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// Membership row exposed on the API.
/// </summary>
public sealed record LedgerMemberDto(
    Guid Id,
    Guid LedgerId,
    Guid UserId,
    LedgerMemberRoleApi Role);