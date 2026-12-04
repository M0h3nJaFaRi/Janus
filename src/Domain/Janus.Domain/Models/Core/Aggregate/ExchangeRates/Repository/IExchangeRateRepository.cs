namespace Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;

/// <summary>
/// Historical exchange rate persistence port (implementation in Infrastructure).
/// </summary>
public interface IExchangeRateRepository
{
    /// <summary>Persists a new historical exchange rate row.</summary>
    Task AddAsync(ExchangeRate rate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads candidate rate rows for selection at posting time.
    /// </summary>
    Task<IReadOnlyList<ExchangeRate>> GetCandidatesAsync(
        string baseCurrencyCode,
        string quoteCurrencyCode,
        Guid? ledgerId,
        CancellationToken cancellationToken = default);

    /// <summary>Loads global and ledger-scoped rates for multi-basis conversion.</summary>
    Task<IReadOnlyList<ExchangeRate>> ListForLedgerAsync(
        Guid? ledgerId,
        CancellationToken cancellationToken = default);
}