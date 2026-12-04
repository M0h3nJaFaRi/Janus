using Janus.Domain.Models.Core.Aggregate.MarketQuotes.Enums;

namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;

/// <summary>Commodity quote persistence port.</summary>
public interface ICommodityQuoteRepository
{
  Task AddAsync(CommodityQuote quote, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<CommodityQuote>> ListCandidatesAsync(
      CommodityKind kind,
      Guid? ledgerId,
      CancellationToken cancellationToken = default);
}