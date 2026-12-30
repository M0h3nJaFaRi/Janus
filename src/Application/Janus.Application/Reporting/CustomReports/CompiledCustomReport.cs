using Janus.Application.Contracts.CustomReports;
using Janus.Application.Contracts.CustomReports.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Reporting.CustomReports;

/// <summary>
/// Validated report specification ready for execution.
/// </summary>
public sealed record CompiledCustomReport(
    IReadOnlyList<CustomReportDimensionApi> Dimensions,
    IReadOnlyList<CustomReportMeasureApi> Measures,
    DateOnly? OccurredFrom,
    DateOnly? OccurredTo,
    IReadOnlyList<LedgerTransactionKindApi> TransactionKinds,
    IReadOnlyList<string> CurrencyCodes,
    int RowLimit);