namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;

/// <summary>
/// Historical exchange rate persistence port (implementation in Infrastructure).
/// </summary>
public interface IExchangeRateRepository
{
    /// <summary>
    /// Loads candidate rate rows for selection at posting time.
    /// </summary>
    Task<IReadOnlyList<ExchangeRate>> GetCandidatesAsync(
        string baseCurrencyCode,
        string quoteCurrencyCode,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);
}