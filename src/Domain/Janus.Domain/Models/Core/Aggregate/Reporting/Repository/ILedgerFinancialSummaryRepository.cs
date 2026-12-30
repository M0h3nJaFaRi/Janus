using Janus.Domain.Models.Core.Aggregate.Reporting;
using Janus.Domain.Models.Core.Aggregate.Reporting.Enums;

namespace Janus.Domain.Models.Core.Aggregate.Reporting.Repository;

public interface ILedgerFinancialSummaryRepository
{
    Task<bool> TryAddAsync(LedgerFinancialSummary summary, CancellationToken cancellationToken = default);

    Task<LedgerFinancialSummary?> GetAsync(
        Guid ledgerId,
        FinancialSummaryPeriodKind periodKind,
        DateOnly periodStartOn,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LedgerFinancialSummary>> ListRecentAsync(
        Guid ledgerId,
        FinancialSummaryPeriodKind? periodKind,
        int take,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> ListLedgerIdsAsync(CancellationToken cancellationToken = default);
}