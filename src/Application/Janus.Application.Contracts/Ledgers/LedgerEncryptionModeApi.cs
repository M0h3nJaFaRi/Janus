namespace Janus.Application.Contracts.Ledgers;

/// <summary>
/// API-facing encryption policy (mirrors domain <c>EncryptionMode</c>).
/// </summary>
public enum LedgerEncryptionModeApi : byte
{
    None = 0,
}