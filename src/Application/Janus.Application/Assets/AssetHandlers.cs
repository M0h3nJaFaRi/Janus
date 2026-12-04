using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Assets;
using Janus.Application.Contracts.Assets.AddAssetLot;
using Janus.Application.Contracts.Assets.CreateAsset;
using Janus.Application.Contracts.Assets.GetAsset;
using Janus.Application.Contracts.Assets.ListAssets;
using Janus.Application.Contracts.Assets.DisposeAsset;
using Janus.Application.Contracts.Assets.RecordValuation;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Repository;
using Janus.Domain.Models.Core.Aggregate.Assets;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Services;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Assets;

internal sealed class ListAssetsAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ListAssetsQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(ListAssetsQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class ListAssetsQueryHandler(IAssetRepository assets)
    : IQueryHandler<ListAssetsQuery, IReadOnlyList<AssetDto>>
{
    public async Task<IReadOnlyList<AssetDto>> HandleAsync(ListAssetsQuery request, CancellationToken cancellationToken)
    {
        var list = await assets.ListForLedgerAsync(request.LedgerId, cancellationToken).ConfigureAwait(false);
        return list.Select(a => a.ToDto(request.AsOf)).ToArray();
    }
}

internal sealed class GetAssetAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<GetAssetQuery>
{
    public Task<AuthorizationResult> AuthorizeAsync(GetAssetQuery request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(
            currentUser, members, request.LedgerId, cancellationToken,
            LedgerMemberRole.Owner, LedgerMemberRole.Editor, LedgerMemberRole.Viewer);
}

internal sealed class GetAssetQueryHandler(IAssetRepository assets)
    : IQueryHandler<GetAssetQuery, AssetDto>
{
    public async Task<AssetDto> HandleAsync(GetAssetQuery request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);
        return asset.ToDto(request.AsOf);
    }
}

internal sealed class CreateAssetAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<CreateAssetCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(CreateAssetCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class CreateAssetCommandHandler(
    ILedgerRepository ledgers,
    IAccountRepository accounts,
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<CreateAssetCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(CreateAssetCommand request, CancellationToken cancellationToken)
    {
        _ = await ledgers.GetByIdAsync(request.LedgerId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Ledger", request.LedgerId);

        var account = await accounts.GetByIdAsync(request.LedgerId, request.AssetAccountId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Account", request.AssetAccountId);

        ValidateAssetAccount(account, request.CurrencyCode);
        EnsureAssetAccountBudgetScope(account, request.Kind.ToDomain());

        var asset = Asset.CreateWithInitialLot(
            Guid.CreateVersion7(),
            request.LedgerId,
            request.Name,
            request.Kind.ToDomain(),
            request.AssetAccountId,
            request.CurrencyCode,
            request.Quantity,
            request.UnitCost,
            request.AcquisitionFees,
            request.AcquiredOn,
            request.Memo);

        if (request.PreciousMetalProfile is { } profile)
        {
            asset.ConfigurePreciousMetalProfile(
                profile.WeightGrams,
                profile.PurityKarat,
                profile.MakingChargeAmount,
                profile.TaxAmount,
                profile.CoinDenomination);
        }

        await assets.AddAsync(asset, cancellationToken).ConfigureAwait(false);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto();
    }

    private static void ValidateAssetAccount(Domain.Models.Core.Aggregate.Accounts.Account account, string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();
        if (!string.Equals(account.CurrencyCode, code, StringComparison.Ordinal))
            throw new InvalidOperationException("Asset currency must match the asset account currency.");

        if (account.Type != AccountType.Asset)
            throw new InvalidOperationException("Asset account must be an asset-type chart account.");
    }

    private static void EnsureAssetAccountBudgetScope(Domain.Models.Core.Aggregate.Accounts.Account account, AssetKind kind)
    {
        if (!AccountBudgetParticipationDefaults.AssetKindRequiresOffBudgetAccount(kind))
            return;

        if (account.BudgetParticipation != BudgetParticipation.OffBudget)
            throw new InvalidOperationException("Capital asset register accounts must be off-budget (LED-11).");
    }
}

internal sealed class AddAssetLotAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<AddAssetLotCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(AddAssetLotCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class AddAssetLotCommandHandler(
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<AddAssetLotCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(AddAssetLotCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        asset.AddLot(request.Quantity, request.UnitCost, request.AcquisitionFees, request.AcquiredOn);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto();
    }
}

internal sealed class RecordAssetValuationAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<RecordAssetValuationCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(RecordAssetValuationCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class RecordAssetValuationCommandHandler(
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<RecordAssetValuationCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(RecordAssetValuationCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        asset.RecordManualValuation(request.EffectiveOn, request.MarketValue, request.Memo);
        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto(request.EffectiveOn);
    }
}

internal sealed class DisposeAssetAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<DisposeAssetCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(DisposeAssetCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class DisposeAssetCommandHandler(
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<DisposeAssetCommand, AssetDisposalDto>
{
    public async Task<AssetDisposalDto> HandleAsync(DisposeAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        var disposal = asset.RecordDisposal(
            request.DisposedOn,
            request.Quantity,
            request.GrossProceeds,
            request.DisposalFees);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return disposal.ToDto();
    }
}