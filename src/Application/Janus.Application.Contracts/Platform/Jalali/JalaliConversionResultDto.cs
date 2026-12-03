namespace Janus.Application.Contracts.Platform.Jalali;

public sealed record JalaliConversionResultDto(
    DateOnly? GregorianDate,
    int? JalaliYear,
    int? JalaliMonth,
    int? JalaliDay,
    string? JalaliFormatted);