namespace Janus.Domain.Models.Core.Aggregate.Currencies.Repository;

/// <summary>
/// Platform currency persistence port (implementation in Infrastructure).
/// </summary>
public interface ICurrencyRepository
{
    /// <summary>
    /// Returns true when an active currency with the given ISO code exists.
    /// </summary>
    Task<bool> ExistsActiveAsync(string currencyCode, CancellationToken cancellationToken = default);
}