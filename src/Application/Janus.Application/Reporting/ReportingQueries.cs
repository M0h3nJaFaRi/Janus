using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Janus.Application.Contracts.Reporting.Export;
using Janus.Application.Contracts.Reporting.Export.Enums;
using Janus.Application.Contracts.Reporting.IncomeVsExpense;
using Janus.Application.Contracts.Reporting.SpendingByCategory;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using System.Text.Json;

namespace Janus.Application.Reporting;

internal sealed class GetSpendingByCategoryReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetSpendingByCategoryReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetSpendingByCategoryReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetSpendingByCategoryReportQueryHandler(ILedgerReportReadModel readModel)
    : IQueryHandler<GetSpendingByCategoryReportQuery, SpendingByCategoryReportDto>
{
    public async Task<SpendingByCategoryReportDto> HandleAsync(
        GetSpendingByCategoryReportQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await readModel.GetExpenseAllocationsAsync(
            request.LedgerId,
            request.From,
            request.To,
            NormalizeCurrency(request.CurrencyCode),
            cancellationToken).ConfigureAwait(false);

        return LedgerReportAggregator.BuildSpendingByCategory(
            request.LedgerId,
            request.From,
            request.To,
            request.CurrencyCode?.Trim().ToUpperInvariant(),
            rows);
    }

    private static string? NormalizeCurrency(string? currencyCode) =>
        string.IsNullOrWhiteSpace(currencyCode) ? null : currencyCode.Trim().ToUpperInvariant();
}

internal sealed class GetIncomeVsExpenseReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetIncomeVsExpenseReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetIncomeVsExpenseReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetIncomeVsExpenseReportQueryHandler(ILedgerReportReadModel readModel)
    : IQueryHandler<GetIncomeVsExpenseReportQuery, IncomeVsExpenseReportDto>
{
    public async Task<IncomeVsExpenseReportDto> HandleAsync(
        GetIncomeVsExpenseReportQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await readModel.GetIncomeExpenseMovementsAsync(
            request.LedgerId,
            request.From,
            request.To,
            string.IsNullOrWhiteSpace(request.CurrencyCode) ? null : request.CurrencyCode.Trim().ToUpperInvariant(),
            cancellationToken).ConfigureAwait(false);

        return LedgerReportAggregator.BuildIncomeVsExpense(
            request.LedgerId,
            request.From,
            request.To,
            request.CurrencyCode?.Trim().ToUpperInvariant(),
            rows);
    }
}

internal sealed class GetLedgerFullExportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetLedgerFullExportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetLedgerFullExportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetLedgerFullExportQueryHandler(
    LedgerFullExportComposer composer,
    IReportDocumentWriter documentWriter)
    : IQueryHandler<GetLedgerFullExportQuery, ExportFileDto>
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public async Task<ExportFileDto> HandleAsync(GetLedgerFullExportQuery request, CancellationToken cancellationToken)
    {
        var payload = await composer.ComposeAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);

        return request.Format switch
        {
            LedgerFullExportFormatApi.Excel => documentWriter.WriteFullLedgerExcel(payload),
            LedgerFullExportFormatApi.Json => new ExportFileDto(
                $"ledger-{request.LedgerId:N}-export.json",
                "application/json",
                JsonSerializer.SerializeToUtf8Bytes(payload, JsonOptions)),
            _ => throw new ArgumentOutOfRangeException(nameof(request.Format)),
        };
    }
}

internal sealed class ExportReportFileAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ExportReportFileQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ExportReportFileQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class ExportReportFileQueryHandler(
    ILedgerReportReadModel readModel,
    IReportDocumentWriter documentWriter)
    : IQueryHandler<ExportReportFileQuery, ExportFileDto>
{
    public async Task<ExportFileDto> HandleAsync(ExportReportFileQuery request, CancellationToken cancellationToken)
    {
        var currency = string.IsNullOrWhiteSpace(request.CurrencyCode) ? null : request.CurrencyCode.Trim().ToUpperInvariant();
        var asPdf = request.Format == ReportExportFormatApi.Pdf;

        return request.ReportType switch
        {
            ReportTypeApi.SpendingByCategory =>
                documentWriter.WriteSpendingByCategory(
                    LedgerReportAggregator.BuildSpendingByCategory(
                        request.LedgerId,
                        request.From,
                        request.To,
                        currency,
                        await readModel.GetExpenseAllocationsAsync(request.LedgerId, request.From, request.To, currency, cancellationToken)),
                    asPdf),
            ReportTypeApi.IncomeVsExpense =>
                documentWriter.WriteIncomeVsExpense(
                    LedgerReportAggregator.BuildIncomeVsExpense(
                        request.LedgerId,
                        request.From,
                        request.To,
                        currency,
                        await readModel.GetIncomeExpenseMovementsAsync(request.LedgerId, request.From, request.To, currency, cancellationToken)),
                    asPdf),
            _ => throw new ArgumentOutOfRangeException(nameof(request.ReportType)),
        };
    }
}