using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Assets;

namespace Janus.Application.Contracts.Assets.ListAssets;

public sealed record ListAssetsQuery(Guid LedgerId, DateOnly? AsOf) : IQuery<IReadOnlyList<AssetDto>>;