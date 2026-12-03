using Common.Application.Authorization.Abstraction;
using Common.Application.Cqrs.Abstractions.Queries;
using Janus.Application.Contracts.Platform.Jalali.Enums;

namespace Janus.Application.Contracts.Platform.Jalali;

/// <summary>LED-09 Gregorian ↔ Jalali conversion.</summary>
public sealed record ConvertJalaliDateQuery(
    JalaliConversionDirectionApi Direction,
    DateOnly? GregorianDate,
    int? JalaliYear,
    int? JalaliMonth,
    int? JalaliDay) : IQuery<JalaliConversionResultDto>, IAllowAnonymous;