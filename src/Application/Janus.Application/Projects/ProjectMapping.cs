using Janus.Application.Contracts.Projects;
using Janus.Application.Contracts.Projects.Enums;
using Janus.Domain.Models.Core.Aggregate.Projects;
using Janus.Domain.Models.Core.Aggregate.Projects.Enums;
using Janus.Domain.Models.Core.ValueObjects;

namespace Janus.Application.Projects;

internal static class ProjectMapping
{
    public static LedgerProjectDto ToDto(this LedgerProject row) =>
        new(
            row.Id,
            row.LedgerId,
            row.Name,
            row.Kind.ToApi(),
            row.CurrencyCode?.Value,
            row.BudgetAmount,
            row.StartsOn,
            row.EndsOn,
            row.Notes,
            row.IsArchived);

    public static LedgerProjectKind ToDomain(this LedgerProjectKindApi kind) => kind switch
    {
        LedgerProjectKindApi.Project => LedgerProjectKind.Project,
        LedgerProjectKindApi.Trip => LedgerProjectKind.Trip,
        LedgerProjectKindApi.Event => LedgerProjectKind.Event,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    private static LedgerProjectKindApi ToApi(this LedgerProjectKind kind) => kind switch
    {
        LedgerProjectKind.Project => LedgerProjectKindApi.Project,
        LedgerProjectKind.Trip => LedgerProjectKindApi.Trip,
        LedgerProjectKind.Event => LedgerProjectKindApi.Event,
        _ => throw new ArgumentOutOfRangeException(nameof(kind)),
    };

    public static CurrencyCode? ToCurrency(string? code) =>
        string.IsNullOrWhiteSpace(code) ? null : CurrencyCode.Create(code);
}