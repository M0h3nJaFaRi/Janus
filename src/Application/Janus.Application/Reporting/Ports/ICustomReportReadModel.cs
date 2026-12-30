using Janus.Application.Reporting.CustomReports;

namespace Janus.Application.Reporting.Ports;

/// <summary>
/// Executes compiled custom reports with ledger isolation.
/// </summary>
public interface ICustomReportReadModel
{
    Task<CustomReportExecutionResult> ExecuteAsync(
        Guid ledgerId,
        CompiledCustomReport compiled,
        CancellationToken cancellationToken);
}

/// <summary>
/// Raw execution output from the read model.
/// </summary>
public sealed record CustomReportExecutionResult(
    IReadOnlyList<string> DimensionColumns,
    IReadOnlyList<string> MeasureColumns,
    IReadOnlyList<CustomReportExecutionRow> Rows,
    bool Truncated,
    int RowLimitApplied);

public sealed record CustomReportExecutionRow(
    IReadOnlyList<string?> DimensionValues,
    IReadOnlyList<decimal> MeasureValues);