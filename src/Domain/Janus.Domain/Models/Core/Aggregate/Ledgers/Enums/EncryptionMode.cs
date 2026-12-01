using System.ComponentModel;

namespace Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;

/// <summary>
/// Ledger data encryption policy (E2EE reserved for a future milestone).
/// </summary>
public enum EncryptionMode : byte
{
    /// <summary>
    /// No client-side encryption; server holds plaintext ledger data (M0 default).
    /// </summary>
    [Description("بدون رمزنگاری")]
    None = 0,
}