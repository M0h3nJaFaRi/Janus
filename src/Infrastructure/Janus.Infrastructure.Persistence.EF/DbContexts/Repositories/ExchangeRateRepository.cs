using Janus.Domain.Models.Core.Aggregate.ExchangeRates;
using Janus.Domain.Models.Core.Aggregate.ExchangeRates.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class ExchangeRateRepository(JanusDbContext dbContext) : IExchangeRateRepository
{
    public async Task AddAsync(ExchangeRate rate, CancellationToken cancellationToken = default)
    {
        await dbContext.ExchangeRates.AddAsync(rate, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ExchangeRate>> GetCandidatesAsync(
        string baseCurrencyCode,
        string quoteCurrencyCode,
        Guid? ledgerId,
        CancellationToken cancellationToken = default)
    {
        var baseCode = baseCurrencyCode.Trim().ToUpperInvariant();
        var quoteCode = quoteCurrencyCode.Trim().ToUpperInvariant();

        return await dbContext.ExchangeRates.AsNoTracking()
            .Where(r => r.DeletedAt == null
                && (r.LedgerId == null || r.LedgerId == ledgerId)
                && ((r.BaseCurrencyCode == baseCode && r.QuoteCurrencyCode == quoteCode)
                    || (r.BaseCurrencyCode == quoteCode && r.QuoteCurrencyCode == baseCode)))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<ExchangeRate>> ListForLedgerAsync(
        Guid? ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.ExchangeRates.AsNoTracking()
            .Where(r => r.DeletedAt == null && (r.LedgerId == null || r.LedgerId == ledgerId))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}