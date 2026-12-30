using Janus.Application.Contracts.CustomReports.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Contracts.CustomReports;

public sealed record CustomReportQuerySpecDto(
    IReadOnlyList<CustomReportDimensionApi> Dimensions,
    IReadOnlyList<CustomReportMeasureApi> Measures,
    CustomReportFilterDto? Filter,
    int? RowLimit);

public sealed record CustomReportFilterDto(
    DateOnly? OccurredFrom,
    DateOnly? OccurredTo,
    IReadOnlyList<LedgerTransactionKindApi>? TransactionKinds,
    IReadOnlyList<string>? CurrencyCodes);

public sealed record CustomReportCatalogDto(
    IReadOnlyList<CustomReportCatalogEntryDto> Dimensions,
    IReadOnlyList<CustomReportCatalogEntryDto> Measures,
    int DefaultRowLimit,
    int MaxRowLimit,
    int MaxDimensions,
    int MaxMeasures,
    int QueryTimeoutSeconds);

public sealed record CustomReportCatalogEntryDto(string Id, string Label);

public sealed record CustomReportResultDto(
    Guid LedgerId,
    IReadOnlyList<string> DimensionColumns,
    IReadOnlyList<string> MeasureColumns,
    IReadOnlyList<CustomReportRowDto> Rows,
    bool Truncated,
    int RowLimitApplied,
    int QueryTimeoutSeconds);

public sealed record CustomReportRowDto(
    IReadOnlyList<string?> DimensionValues,
    IReadOnlyList<decimal> MeasureValues);