using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Platform.Money.Enums;

namespace Janus.Application.Contracts.Platform.Money;

/// <summary>LED-09 rial/toman display helpers.</summary>
public sealed record FormatMoneyDisplayQuery(
    decimal AmountRials,
    MoneyDisplayUnitApi Unit,
    bool PersianDigits) : IQuery<MoneyDisplayResultDto>, IAllowAnonymous;