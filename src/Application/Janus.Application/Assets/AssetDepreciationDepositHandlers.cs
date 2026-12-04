using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Assets;
using Janus.Application.Contracts.Assets.ConfigureDepreciation;
using Janus.Application.Contracts.Assets.ConfigureDepositInterest;
using Janus.Application.Contracts.Assets.DepositInterest;
using Janus.Application.Contracts.Persistence;
using Janus.Application.LedgerTransactions;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Entities;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Aggregate.JournalEntries.Repository;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Assets;

internal sealed class ConfigureAssetDepreciationScheduleAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ConfigureAssetDepreciationScheduleCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ConfigureAssetDepreciationScheduleCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ConfigureAssetDepreciationScheduleCommandHandler(
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ConfigureAssetDepreciationScheduleCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(ConfigureAssetDepreciationScheduleCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        asset.ConfigureDepreciationSchedule(
            request.Method.ToDomain(),
            request.DepreciableBasis,
            request.SalvageValue,
            request.LifeMonths,
            request.DecliningBalanceMultiplier,
            request.StartOn);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto();
    }
}

internal sealed class ConfigureAssetDepositInterestPlanAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ConfigureAssetDepositInterestPlanCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ConfigureAssetDepositInterestPlanCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ConfigureAssetDepositInterestPlanCommandHandler(
    IAssetRepository assets,
    IAccountRepository accounts,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ConfigureAssetDepositInterestPlanCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(ConfigureAssetDepositInterestPlanCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        var incomeAccount = await accounts.GetByIdAsync(request.LedgerId, request.IncomeAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.IncomeAccountId);

        if (incomeAccount.Type != AccountType.Income)
            throw new InvalidOperationException("Income account must be an income-type chart account.");

        if (!string.Equals(incomeAccount.CurrencyCode, asset.CurrencyCode, StringComparison.Ordinal))
            throw new InvalidOperationException("Income account currency must match the deposit asset currency.");

        asset.ConfigureDepositInterestPlan(
            request.AnnualNominalRate,
            request.AccrualDayOfMonth,
            request.IncomeAccountId,
            request.AccruesFrom,
            request.IsActive);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto();
    }
}

internal sealed class AccrueDueDepositInterestCommandHandler(
    IAssetDepositInterestAccrualRepository accruals,
    IAssetRepository assets,
    MonthLockPostingGuard monthLock,
    IAccountRepository accounts,
    IJournalEntryRepository journalEntries,
    ILedgerTransactionRepository transactions,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AccrueDueDepositInterestCommand, AccrueDueDepositInterestResultDto>
{
    public async Task<AccrueDueDepositInterestResultDto> HandleAsync(
        AccrueDueDepositInterestCommand request,
        CancellationToken cancellationToken)
    {
        var plans = await accruals.ListActivePlansAsync(cancellationToken).ConfigureAwait(false);
        var scheduled = 0;

        foreach (var plan in plans)
        {
            var asset = await assets.GetByIdAsync(plan.LedgerId, plan.AssetId, cancellationToken).ConfigureAwait(false);
            if (asset is null)
                continue;

            var principal = AssetCostBasisCalculator.RemainingCostBasis(asset.Lots);
            foreach (var (start, end) in DepositInterestPeriodEnumerator.EnumerateDue(plan.AccruesFrom, plan.AccrualDayOfMonth, request.AsOfDate))
            {
                var interest = DepositInterestAccrualCalculator.Compute(principal, plan.AnnualNominalRate, start, end);
                if (interest <= 0m)
                    continue;

                var accrualId = AssetDepositInterestAccrualIds.Create(plan.AssetId, end);
                var pending = AssetDepositInterestAccrual.CreatePending(
                    accrualId,
                    plan.LedgerId,
                    plan.AssetId,
                    start,
                    end,
                    principal,
                    interest,
                    asset.CurrencyCode);

                if (await accruals.TryAddPendingAsync(pending, cancellationToken).ConfigureAwait(false))
                    scheduled++;
            }
        }

        var due = await accruals.ListDuePendingAsync(request.AsOfDate, cancellationToken).ConfigureAwait(false);
        var posted = 0;
        var skipped = 0;

        foreach (var accrual in due)
        {
            var tracked = await accruals.GetByIdForUpdateAsync(accrual.LedgerId, accrual.Id, cancellationToken).ConfigureAwait(false);
            if (tracked is null || tracked.Status != AssetDepositInterestAccrualStatus.Pending)
                continue;

            var asset = await assets.GetByIdAsync(tracked.LedgerId, tracked.AssetId, cancellationToken).ConfigureAwait(false);
            var plan = asset?.DepositInterestPlan;
            if (asset is null || plan is null || !plan.IsActive)
            {
                skipped++;
                continue;
            }

            await DepositInterestAccrualPoster.PostAsync(
                tracked,
                plan,
                asset.AssetAccountId,
                monthLock,
                accounts,
                journalEntries,
                transactions,
                unitOfWork,
                cancellationToken).ConfigureAwait(false);
            posted++;
        }

        return new AccrueDueDepositInterestResultDto(plans.Count, scheduled, posted, skipped);
    }
}