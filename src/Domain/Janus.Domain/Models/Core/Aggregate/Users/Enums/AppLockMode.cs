using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Users.Enums;

/// <summary>
/// CLT-01 preference: how the client app should gate access (enforced on device; synced as metadata only).
/// </summary>
public enum AppLockMode : byte
{
    /// <summary>No app lock.</summary>
    [Description("بدون قفل")]
    None = 0,

    /// <summary>PIN or passcode on device.</summary>
    [Description("رمز")]
    Pin = 1,

    /// <summary>Biometric unlock on device.</summary>
    [Description("بیومتریک")]
    Biometric = 2,
}