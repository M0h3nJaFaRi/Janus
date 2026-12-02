namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// Ledger workspace summary returned by list/get APIs.
/// </summary>
public sealed record LedgerDto(
    Guid Id,
    string Name,
    string BaseCurrencyCode,
    LedgerEncryptionModeApi EncryptionMode);

/// <summary>
/// Membership row exposed on the API.
/// </summary>
public sealed record LedgerMemberDto(
    Guid Id,
    Guid LedgerId,
    Guid UserId,
    LedgerMemberRoleApi Role);

/// <summary>
/// Body for <c>POST /ledgers</c>.
/// </summary>
public sealed record CreateLedgerRequest(string Name, string? BaseCurrencyCode);

/// <summary>
/// Body for <c>PATCH /ledgers/{ledgerId}</c>.
/// </summary>
public sealed record UpdateLedgerRequest(string Name, string? BaseCurrencyCode);

/// <summary>
/// Body for <c>POST /ledgers/{ledgerId}/members</c>.
/// </summary>
public sealed record AddLedgerMemberRequest(Guid UserId, LedgerMemberRoleApi Role);

/// <summary>
/// Body for <c>PATCH /ledgers/{ledgerId}/members/{memberId}</c>.
/// </summary>
public sealed record ChangeLedgerMemberRoleRequest(LedgerMemberRoleApi Role);