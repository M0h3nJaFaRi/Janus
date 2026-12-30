using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Application.Exceptions.Adapters;
using Janus.Application.Contracts.CustomReports;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Reporting.CustomReports;

internal sealed class GetCustomReportCatalogAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetCustomReportCatalogQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetCustomReportCatalogQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetCustomReportCatalogQueryHandler : IQueryHandler<GetCustomReportCatalogQuery, CustomReportCatalogDto>
{
    public Task<CustomReportCatalogDto> HandleAsync(GetCustomReportCatalogQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(CustomReportCatalog.BuildCatalogDto());
}

internal sealed class RunCustomReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RunCustomReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(RunCustomReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class RunCustomReportQueryHandler(ICustomReportReadModel readModel)
    : IQueryHandler<RunCustomReportQuery, CustomReportResultDto>
{
    public async Task<CustomReportResultDto> HandleAsync(RunCustomReportQuery request, CancellationToken cancellationToken)
    {
        CompiledCustomReport compiled;
        try
        {
            compiled = CustomReportCompiler.Compile(request.Spec);
        }
        catch (ValidationException)
        {
            throw;
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(CustomReportCatalog.QueryTimeoutSeconds));

        try
        {
            var result = await readModel.ExecuteAsync(request.LedgerId, compiled, timeoutCts.Token).ConfigureAwait(false);
            return new CustomReportResultDto(
                request.LedgerId,
                result.DimensionColumns,
                result.MeasureColumns,
                result.Rows.Select(r => new CustomReportRowDto(r.DimensionValues, r.MeasureValues)).ToList(),
                result.Truncated,
                result.RowLimitApplied,
                CustomReportCatalog.QueryTimeoutSeconds);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ValidationException(
                new Dictionary<string, string[]> { ["Query"] = ["Custom report execution timed out."] });
        }
    }
}