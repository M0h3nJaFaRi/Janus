namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// API-facing member role (mirrors domain <c>LedgerMemberRole</c>).
/// </summary>
public enum LedgerMemberRoleApi : byte
{
    Owner = 0,
    Editor = 1,
    Viewer = 2,
}