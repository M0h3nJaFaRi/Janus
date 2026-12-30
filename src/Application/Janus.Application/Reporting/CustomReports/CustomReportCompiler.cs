using Common.Application.Exceptions.Adapters;
using Janus.Application.Contracts.CustomReports;
using Janus.Application.Contracts.CustomReports.Enums;
using Janus.Application.Contracts.LedgerTransactions.Enums;

namespace Janus.Application.Reporting.CustomReports;

/// <summary>
/// Validates <see cref="CustomReportQuerySpecDto"/> against the allow-list (RPT-12).
/// </summary>
public static class CustomReportCompiler
{
    public static CompiledCustomReport Compile(CustomReportQuerySpecDto spec)
    {
        ArgumentNullException.ThrowIfNull(spec);

        var errors = new Dictionary<string, string[]>(StringComparer.Ordinal);

        if (spec.Dimensions is null || spec.Dimensions.Count == 0)
            errors["Dimensions"] = ["At least one dimension is required."];
        else if (spec.Dimensions.Count > CustomReportCatalog.MaxDimensions)
            errors["Dimensions"] = [$"At most {CustomReportCatalog.MaxDimensions} dimensions are allowed."];
        else if (spec.Dimensions.Distinct().Count() != spec.Dimensions.Count)
            errors["Dimensions"] = ["Duplicate dimensions are not allowed."];
        else if (spec.Dimensions.Any(d => !Enum.IsDefined(d)))
            errors["Dimensions"] = ["Unknown dimension identifier."];

        if (spec.Measures is null || spec.Measures.Count == 0)
            errors["Measures"] = ["At least one measure is required."];
        else if (spec.Measures.Count > CustomReportCatalog.MaxMeasures)
            errors["Measures"] = [$"At most {CustomReportCatalog.MaxMeasures} measures are allowed."];
        else if (spec.Measures.Distinct().Count() != spec.Measures.Count)
            errors["Measures"] = ["Duplicate measures are not allowed."];
        else if (spec.Measures.Any(m => !Enum.IsDefined(m)))
            errors["Measures"] = ["Unknown measure identifier."];

        DateOnly? from = spec.Filter?.OccurredFrom;
        DateOnly? to = spec.Filter?.OccurredTo;
        if (from is not null && to is not null && from > to)
            errors["Filter.OccurredFrom"] = ["OccurredFrom must be on or before OccurredTo."];

        if (from is not null && to is not null)
        {
            var years = to.Value.DayNumber - from.Value.DayNumber;
            if (years > CustomReportCatalog.MaxDateRangeYears * 366)
                errors["Filter"] = [$"Date range cannot exceed {CustomReportCatalog.MaxDateRangeYears} years."];
        }

        var kinds = spec.Filter?.TransactionKinds?.Distinct().ToList() ?? [];
        if (kinds.Count > CustomReportCatalog.MaxTransactionKindsInFilter)
            errors["Filter.TransactionKinds"] = [$"At most {CustomReportCatalog.MaxTransactionKindsInFilter} transaction kinds are allowed."];
        if (kinds.Any(k => !Enum.IsDefined(k)))
            errors["Filter.TransactionKinds"] = ["Unknown transaction kind."];

        var currencies = spec.Filter?.CurrencyCodes?
            .Select(c => c?.Trim().ToUpperInvariant())
            .Where(c => c is not null)
            .Select(c => c!)
            .ToList() ?? [];
        if (currencies.Count > CustomReportCatalog.MaxCurrencyCodesInFilter)
            errors["Filter.CurrencyCodes"] = [$"At most {CustomReportCatalog.MaxCurrencyCodesInFilter} currency codes are allowed."];
        if (currencies.Any(c => c is null or "" || c.Length != 3 || c.Any(ch => ch < 'A' || ch > 'Z')))
            errors["Filter.CurrencyCodes"] = ["Currency codes must be three uppercase ISO letters."];

        var rowLimit = spec.RowLimit ?? CustomReportCatalog.DefaultRowLimit;
        if (rowLimit <= 0 || rowLimit > CustomReportCatalog.MaxRowLimit)
            errors["RowLimit"] = [$"RowLimit must be between 1 and {CustomReportCatalog.MaxRowLimit}."];

        if (errors.Count > 0)
            throw new ValidationException(errors);

        return new CompiledCustomReport(
            spec.Dimensions!,
            spec.Measures!,
            from,
            to,
            kinds,
            currencies,
            rowLimit);
    }
}