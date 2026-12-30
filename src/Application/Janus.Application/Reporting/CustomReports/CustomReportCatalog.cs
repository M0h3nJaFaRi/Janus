using System.ComponentModel;
using System.Reflection;
using Janus.Application.Contracts.CustomReports;
using Janus.Application.Contracts.CustomReports.Enums;

namespace Janus.Application.Reporting.CustomReports;

/// <summary>
/// Allow-listed catalog and limits for RPT-12 (ADR 0020).
/// </summary>
public static class CustomReportCatalog
{
    public const int DefaultRowLimit = 500;

    public const int MaxRowLimit = 5_000;

    public const int MaxDimensions = 2;

    public const int MaxMeasures = 3;

    public const int MaxTransactionKindsInFilter = 8;

    public const int MaxCurrencyCodesInFilter = 16;

    public const int MaxDateRangeYears = 10;

    public const int QueryTimeoutSeconds = 30;

    public static CustomReportCatalogDto BuildCatalogDto() =>
        new(
            Enum.GetValues<CustomReportDimensionApi>()
                .Select(d => new CustomReportCatalogEntryDto(d.ToString(), GetDescription(d)))
                .ToList(),
            Enum.GetValues<CustomReportMeasureApi>()
                .Select(m => new CustomReportCatalogEntryDto(m.ToString(), GetDescription(m)))
                .ToList(),
            DefaultRowLimit,
            MaxRowLimit,
            MaxDimensions,
            MaxMeasures,
            QueryTimeoutSeconds);

    public static string GetDescription<T>(T value) where T : struct, Enum
    {
        var member = typeof(T).GetMember(value.ToString()).FirstOrDefault();
        var description = member?.GetCustomAttribute<DescriptionAttribute>()?.Description;
        return description ?? value.ToString();
    }
}