using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Reporting.PeriodComparison;
using Janus.Application.Ledgers;
using Janus.Application.Reporting.Ports;
using Janus.Domain.Models.Core.Aggregate.BudgetPeriods.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Reporting;

internal sealed class GetBudgetPeriodComparisonReportAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetBudgetPeriodComparisonReportQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetBudgetPeriodComparisonReportQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireMemberAsync(currentUser, members, request.LedgerId, cancellationToken);
}

internal sealed class GetBudgetPeriodComparisonReportQueryHandler(
    IBudgetPeriodRepository periods,
    ILedgerReportReadModel reportReadModel,
    IBudgetPeriodComparisonReadModel comparisonReadModel) : IQueryHandler<GetBudgetPeriodComparisonReportQuery, BudgetPeriodComparisonReportDto>
{
    public async Task<BudgetPeriodComparisonReportDto> HandleAsync(
        GetBudgetPeriodComparisonReportQuery request,
        CancellationToken cancellationToken)
    {
        var currency = string.IsNullOrWhiteSpace(request.CurrencyCode)
            ? null
            : request.CurrencyCode.Trim().ToUpperInvariant();

        var resolved = new List<Janus.Domain.Models.Core.Aggregate.BudgetPeriods.BudgetPeriod>(request.PeriodIds.Count);
        foreach (var periodId in request.PeriodIds)
        {
            var period = await periods.GetByIdAsync(request.LedgerId, periodId, cancellationToken).ConfigureAwait(false)
                ?? throw new NotFoundException("BudgetPeriod", periodId);
            resolved.Add(period);
        }

        var from = resolved.Min(p => p.StartOn);
        var to = resolved.Max(p => p.EndOn);
        var planned = await comparisonReadModel.GetEffectivePlannedBudgetTotalsAsync(
            request.LedgerId,
            request.PeriodIds,
            currency,
            cancellationToken).ConfigureAwait(false);

        var movements = await reportReadModel.GetIncomeExpenseMovementsAsync(
            request.LedgerId,
            from,
            to,
            currency,
            cancellationToken).ConfigureAwait(false);

        return BudgetPeriodComparisonBuilder.Build(
            request.LedgerId,
            currency,
            resolved,
            planned,
            movements);
    }
}