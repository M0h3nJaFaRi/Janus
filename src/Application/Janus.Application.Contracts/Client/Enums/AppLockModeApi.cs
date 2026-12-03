namespace Janus.Application.Contracts.Client.Enums;

/// <summary>CLT-01 app lock mode (no secrets in API).</summary>
public enum AppLockModeApi : byte
{
    None = 0,
    Pin = 1,
    Biometric = 2,
}