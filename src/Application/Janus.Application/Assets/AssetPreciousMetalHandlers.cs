using Common.Application.Authorization.Abstraction;
using Common.Application.Authorization.Contracts;
using Common.Application.Cqrs.Abstractions.Commands.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Assets;
using Janus.Application.Contracts.Assets.ConfigurePreciousMetal;
using Janus.Application.Contracts.Persistence;
using Janus.Application.Ledgers;
using Janus.Domain.Models.Core.Aggregate.Assets.Enums;
using Janus.Domain.Models.Core.Aggregate.Assets.Repository;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Enums;
using Janus.Domain.Models.Core.Aggregate.Ledgers.Repository;

namespace Janus.Application.Assets;

internal sealed class ConfigureAssetPreciousMetalProfileAuthorizationPolicy(
    ICurrentUserAccessor currentUser,
    ILedgerMemberRepository members) : IAuthorizationPolicy<ConfigureAssetPreciousMetalProfileCommand>
{
    public Task<AuthorizationResult> AuthorizeAsync(ConfigureAssetPreciousMetalProfileCommand request, CancellationToken cancellationToken) =>
        LedgerMembership.RequireRoleAsync(currentUser, members, request.LedgerId, cancellationToken, LedgerMemberRole.Owner, LedgerMemberRole.Editor);
}

internal sealed class ConfigureAssetPreciousMetalProfileCommandHandler(
    IAssetRepository assets,
    IJanusUnitOfWork unitOfWork) : ICommandHandler<ConfigureAssetPreciousMetalProfileCommand, AssetDto>
{
    public async Task<AssetDto> HandleAsync(ConfigureAssetPreciousMetalProfileCommand request, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdForUpdateAsync(request.LedgerId, request.AssetId, cancellationToken).ConfigureAwait(false)
            ?? throw new NotFoundException("Asset", request.AssetId);

        if (asset.Kind == AssetKind.Coin && string.IsNullOrWhiteSpace(request.CoinDenomination))
            throw new InvalidOperationException("Coin denomination is required for coin assets.");

        asset.ConfigurePreciousMetalProfile(
            request.WeightGrams,
            request.PurityKarat,
            request.MakingChargeAmount,
            request.TaxAmount,
            request.CoinDenomination);

        await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return asset.ToDto();
    }
}