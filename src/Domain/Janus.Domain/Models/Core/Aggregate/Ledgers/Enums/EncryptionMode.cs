namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

/// <summary>
/// Reserved for future E2EE; only <see cref="None"/> is used in M0.
/// </summary>
public enum EncryptionMode : byte
{
    None = 0,
}