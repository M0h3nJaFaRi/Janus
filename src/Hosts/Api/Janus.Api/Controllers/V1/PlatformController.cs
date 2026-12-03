using Common.Application.Cqrs.Abstractions.Queries.Bus;
using Common.Presentation.Api.Attributes;
using Common.Presentation.Api.VersionController.V1;
using Janus.Application.Contracts.Platform.Currencies;
using Janus.Application.Contracts.Platform.Jalali;
using Janus.Application.Contracts.Platform.Jalali.Enums;
using Janus.Application.Contracts.Platform.Localization;
using Janus.Application.Contracts.Platform.Money;
using Janus.Application.Contracts.Platform.Money.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Janus.Api.Controllers.V1;

/// <summary>PLT-10 platform helpers (LED-07, LED-09).</summary>
[ApiRoute("platform")]
public sealed class PlatformController(IQueryBus queries) : ControllerV1
{
    [HttpGet("currencies")]
    public async Task<IActionResult> ListCurrenciesAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new ListPlatformCurrenciesQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("jalali/convert")]
    public async Task<IActionResult> ConvertJalaliAsync(
        [FromQuery] JalaliConversionDirectionApi direction,
        [FromQuery] DateOnly? gregorianDate,
        [FromQuery] int? jalaliYear,
        [FromQuery] int? jalaliMonth,
        [FromQuery] int? jalaliDay,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new ConvertJalaliDateQuery(direction, gregorianDate, jalaliYear, jalaliMonth, jalaliDay),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("money/display")]
    public async Task<IActionResult> FormatMoneyAsync(
        [FromQuery] decimal amountRials,
        [FromQuery] MoneyDisplayUnitApi unit = MoneyDisplayUnitApi.Toman,
        [FromQuery] bool persianDigits = true,
        CancellationToken cancellationToken = default)
    {
        var result = await queries.SendAsync(
            new FormatMoneyDisplayQuery(amountRials, unit, persianDigits),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("localization/cultures")]
    public async Task<IActionResult> CulturesAsync(CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(new GetSupportedCulturesQuery(), cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }

    [HttpGet("localization/enums")]
    public async Task<IActionResult> LocalizedEnumsAsync(
        [FromQuery] string[] types,
        [FromQuery] string? locale,
        CancellationToken cancellationToken)
    {
        var result = await queries.SendAsync(
            new ListLocalizedEnumsQuery(types, locale),
            cancellationToken).ConfigureAwait(false);
        return OkResponse(result);
    }
}