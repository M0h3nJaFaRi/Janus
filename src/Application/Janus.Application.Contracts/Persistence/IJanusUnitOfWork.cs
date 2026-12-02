namespace Janus.Application.Contracts.Persistence;

/// <summary>
/// Application transaction boundary for Janus persistence (EF implementation in Infrastructure).
/// </summary>
public interface IJanusUnitOfWork
{
    /// <summary>
    /// Persists pending changes to the database.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}