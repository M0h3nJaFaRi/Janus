namespace Janus.Application.Reporting.Ports;

/// <summary>Read-side aggregates for RPT-03 period comparison.</summary>
public interface IBudgetPeriodComparisonReadModel
{
    Task<IReadOnlyDictionary<Guid, decimal>> GetEffectivePlannedBudgetTotalsAsync(
        Guid ledgerId,
        IReadOnlyList<Guid> periodIds,
        string? currencyCode,
        CancellationToken cancellationToken);
}