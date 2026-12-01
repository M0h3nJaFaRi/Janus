using System.ComponentModel;

namespace Common.Infrastructure.Persistence.EF.Enums;

/// <summary>
/// Logical databases wired for EF unit-of-work resolution.
/// </summary>
public enum PersistenceDatabase : byte
{
    /// <summary>
    /// Primary Janus MySQL database.
    /// </summary>
    [Description("پایگاه داده اصلی جانوس")]
    Janus = 0,
}