using Janus.Application.Contracts.Platform.Money;
using Janus.Application.Contracts.Platform.Money.Enums;

namespace Janus.Application.Platform.Ports;

/// <summary>Formats rial/toman for LED-09 display endpoints.</summary>
public interface IPlatformMoneyFormatter
{
    MoneyDisplayResultDto Format(decimal amountRials, MoneyDisplayUnitApi unit, bool persianDigits);
}