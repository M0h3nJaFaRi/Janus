using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.GetAsset;

public sealed record GetAssetQuery(Guid LedgerId, Guid AssetId, DateOnly? AsOf) : IQuery<AssetDto>;