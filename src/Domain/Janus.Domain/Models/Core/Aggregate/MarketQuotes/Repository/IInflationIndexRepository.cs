namespace Janus.Domain.Models.Core.Aggregate.MarketQuotes.Repository;

/// <summary>Inflation index persistence port.</summary>
public interface IInflationIndexRepository
{
  Task AddAsync(InflationIndexPoint point, CancellationToken cancellationToken = default);

  Task<IReadOnlyList<InflationIndexPoint>> ListCandidatesAsync(
      Guid? ledgerId,
      CancellationToken cancellationToken = default);
}