namespace Common.Infrastructure.Persistence.EF.Enums;

/// <summary>
/// Logical databases wired for EF unit-of-work resolution.
/// </summary>
public enum PersistenceDatabase
{
    /// <summary>
    /// Primary Janus MySQL database.
    /// </summary>
    Janus = 0,
}