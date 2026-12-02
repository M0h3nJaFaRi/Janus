namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// API-facing encryption policy (mirrors domain <c>EncryptionMode</c>).
/// </summary>
public enum LedgerEncryptionModeApi : byte
{
    None = 0,
}

/// <summary>
/// API-facing member role (mirrors domain <c>LedgerMemberRole</c>).
/// </summary>
public enum LedgerMemberRoleApi : byte
{
    Owner = 0,
    Editor = 1,
    Viewer = 2,
}