using Common.Application.Cqrs.Abstractions.Commands.Bus;
using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Api.Extensions;
using Janus.Application.Contracts.Assets.AddAssetLot;
using Janus.Application.Contracts.Assets.CreateAsset;
using Janus.Application.Contracts.Assets.DisposeAsset;
using Janus.Application.Contracts.Assets.GetAsset;
using Janus.Application.Contracts.Assets.ListAssets;
using Janus.Application.Contracts.Assets.RecordValuation;
using Janus.Application.Contracts.Assets.ConfigureDepreciation;
using Janus.Application.Contracts.Assets.ConfigureDepositInterest;
using Janus.Application.Contracts.Assets.ConfigurePreciousMetal;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

[ApiRoute("ledgers/{ledgerId:guid}/assets")]
public sealed class LedgerAssetsController(ICommandBus commands, IQueryBus queries) : ControllerV1
{
    [HttpGet]
    public async Task<IActionResult> ListAsync(
        [FromRoute] Guid ledgerId,
        [FromQuery] DateOnly? asOf,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListAssetsQuery(ledgerId, asOf), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("{assetId:guid}")]
    public async Task<IActionResult> GetAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromQuery] DateOnly? asOf,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetAssetQuery(ledgerId, assetId, asOf), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromRoute] Guid ledgerId,
        [FromBody] CreateAssetRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new CreateAssetCommand(
                ledgerId,
                body.Name,
                body.Kind,
                body.AssetAccountId,
                body.CurrencyCode,
                body.Quantity,
                body.UnitCost,
                body.AcquisitionFees,
                body.AcquiredOn,
                body.Memo,
                body.PreciousMetalProfile,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return CreatedResponse(result);
    }

    [HttpPost("{assetId:guid}/lots")]
    public async Task<IActionResult> AddLotAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] AddAssetLotRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new AddAssetLotCommand(
                ledgerId,
                assetId,
                body.Quantity,
                body.UnitCost,
                body.AcquisitionFees,
                body.AcquiredOn,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{assetId:guid}/disposals")]
    public async Task<IActionResult> DisposeAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] DisposeAssetRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new DisposeAssetCommand(
                ledgerId,
                assetId,
                body.DisposedOn,
                body.Quantity,
                body.GrossProceeds,
                body.DisposalFees,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPost("{assetId:guid}/valuations")]
    public async Task<IActionResult> RecordValuationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] RecordAssetValuationRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new RecordAssetValuationCommand(
                ledgerId,
                assetId,
                body.EffectiveOn,
                body.MarketValue,
                body.Memo,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("{assetId:guid}/depreciation-schedule")]
    public async Task<IActionResult> ConfigureDepreciationAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] ConfigureAssetDepreciationScheduleRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ConfigureAssetDepreciationScheduleCommand(
                ledgerId,
                assetId,
                body.Method,
                body.DepreciableBasis,
                body.SalvageValue,
                body.LifeMonths,
                body.DecliningBalanceMultiplier,
                body.StartOn,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("{assetId:guid}/deposit-interest-plan")]
    public async Task<IActionResult> ConfigureDepositInterestAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] ConfigureAssetDepositInterestPlanRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ConfigureAssetDepositInterestPlanCommand(
                ledgerId,
                assetId,
                body.AnnualNominalRate,
                body.AccrualDayOfMonth,
                body.IncomeAccountId,
                body.AccruesFrom,
                body.IsActive,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpPut("{assetId:guid}/precious-metal-profile")]
    public async Task<IActionResult> ConfigurePreciousMetalProfileAsync(
        [FromRoute] Guid ledgerId,
        [FromRoute] Guid assetId,
        [FromBody] ConfigureAssetPreciousMetalProfileRequest body,
        CancellationToken cancellationToken)
    {
        var idempotencyId = HttpContext.RequireIdempotencyId();
        var result = await commands.SendAsync(
            new ConfigureAssetPreciousMetalProfileCommand(
                ledgerId,
                assetId,
                body.WeightGrams,
                body.PurityKarat,
                body.MakingChargeAmount,
                body.TaxAmount,
                body.CoinDenomination,
                idempotencyId),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}