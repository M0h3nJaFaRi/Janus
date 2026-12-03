using Common.Framework.Extentions.Currency;
using Janus.Application.Contracts.Platform.Money;
using Janus.Application.Contracts.Platform.Money.Enums;
using Janus.Application.Platform.Ports;
using Janus.Domain.Models.Core.Services;

namespace Janus.Infrastructure.Platform;

internal sealed class PlatformMoneyFormatter : IPlatformMoneyFormatter
{
    public MoneyDisplayResultDto Format(decimal amountRials, MoneyDisplayUnitApi unit, bool persianDigits)
    {
        var tomans = IranianMoneyUnits.RialsToTomans(amountRials);
        var formatted = unit switch
        {
            MoneyDisplayUnitApi.Toman when persianDigits => amountRials.ToTomanString(),
            MoneyDisplayUnitApi.Rial when persianDigits => amountRials.ToRialString(),
            MoneyDisplayUnitApi.Toman => tomans.ToString("N2", System.Globalization.CultureInfo.InvariantCulture) + " toman",
            _ => amountRials.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) + " IRR",
        };

        return new MoneyDisplayResultDto(amountRials, tomans, formatted);
    }
}