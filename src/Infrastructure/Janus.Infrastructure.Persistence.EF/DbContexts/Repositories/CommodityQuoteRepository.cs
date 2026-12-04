using Janus.Domain.Models.Core.Aggregate.MarketQuotes;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;
using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;
using Microsoft.EntityFrameworkCore;

namespace Janus.Infrastructure.Persistence.EF.DbContexts.Repositories;

internal sealed class CommodityQuoteRepository(JanusDbContext dbContext) : ICommodityQuoteRepository
{
    public async Task AddAsync(CommodityQuote quote, CancellationToken cancellationToken = default)
    {
        await dbContext.CommodityQuotes.AddAsync(quote, cancellationToken).ConfigureAwait(false);
    }

    public async Task<IReadOnlyList<CommodityQuote>> ListCandidatesAsync(
        CommodityKind kind,
        Guid? ledgerId,
        CancellationToken cancellationToken = default) =>
        await dbContext.CommodityQuotes.AsNoTracking()
            .Where(q => q.DeletedAt == null
                && q.Kind == kind
                && (q.LedgerId == null || q.LedgerId == ledgerId))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}