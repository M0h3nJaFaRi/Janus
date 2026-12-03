using System.ComponentModel;
using System.Reflection;
using Common.Application.Cqrs.Abstractions.Queries.Handler;
using Common.Domain.Exceptions.Adapters;
using Janus.Application.Contracts.Client.Enums;
using Janus.Application.Contracts.Client.Settings;
using Janus.Application.Platform.Ports;
using Janus.Application.Contracts.Platform.Currencies;
using Janus.Application.Contracts.Platform.Jalali;
using Janus.Application.Contracts.Platform.Jalali.Enums;
using Janus.Application.Contracts.Platform.Localization;
using Janus.Application.Contracts.Platform.Money;
using Janus.Application.Contracts.Platform.Money.Enums;
using Janus.Domain.Models.Core.Aggregate.Accounts.Enums;
using Janus.Domain.Models.Core.Aggregate.LedgerTransactions.Enums;
using Janus.Domain.Models.Core.Services;

namespace Janus.Application.Platform;

internal sealed class GetSupportedCulturesQueryHandler : IQueryHandler<GetSupportedCulturesQuery, SupportedCulturesDto>
{
    public Task<SupportedCulturesDto> HandleAsync(GetSupportedCulturesQuery request, CancellationToken cancellationToken)
    {
        var cultures = new[]
        {
            new CultureOptionDto("fa-IR", "فارسی", true),
            new CultureOptionDto("en-US", "English", false),
        };
        return Task.FromResult(new SupportedCulturesDto(cultures));
    }
}

internal sealed class ListPlatformCurrenciesQueryHandler(IPlatformCurrencyCatalog catalog)
    : IQueryHandler<ListPlatformCurrenciesQuery, IReadOnlyList<PlatformCurrencyDto>>
{
    public Task<IReadOnlyList<PlatformCurrencyDto>> HandleAsync(
        ListPlatformCurrenciesQuery request,
        CancellationToken cancellationToken) =>
        catalog.ListAsync(cancellationToken);
}

internal sealed class ConvertJalaliDateQueryHandler : IQueryHandler<ConvertJalaliDateQuery, JalaliConversionResultDto>
{
    public Task<JalaliConversionResultDto> HandleAsync(ConvertJalaliDateQuery request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return request.Direction switch
        {
            JalaliConversionDirectionApi.GregorianToJalali when request.GregorianDate is { } g =>
                Task.FromResult(ToGregorianToJalali(g)),
            JalaliConversionDirectionApi.JalaliToGregorian when request.JalaliYear is int y && request.JalaliMonth is int m && request.JalaliDay is int d =>
                Task.FromResult(ToJalaliToGregorian(y, m, d)),
            _ => throw new InvariantViolationException("Provide gregorianDate or jalaliYear/month/day matching direction."),
        };
    }

    private static JalaliConversionResultDto ToGregorianToJalali(DateOnly gregorian)
    {
        var jalali = JalaliCalendarConversion.ToJalali(gregorian);
        return new JalaliConversionResultDto(
            gregorian,
            jalali.Year,
            jalali.Month,
            jalali.Day,
            JalaliCalendarConversion.FormatJalali(jalali));
    }

    private static JalaliConversionResultDto ToJalaliToGregorian(int year, int month, int day)
    {
        var gregorian = JalaliCalendarConversion.ToGregorian(year, month, day);
        var jalali = JalaliCalendarConversion.ToJalali(gregorian);
        return new JalaliConversionResultDto(
            gregorian,
            jalali.Year,
            jalali.Month,
            jalali.Day,
            JalaliCalendarConversion.FormatJalali(jalali));
    }
}

internal sealed class FormatMoneyDisplayQueryHandler(IPlatformMoneyFormatter formatter)
    : IQueryHandler<FormatMoneyDisplayQuery, MoneyDisplayResultDto>
{
    public Task<MoneyDisplayResultDto> HandleAsync(FormatMoneyDisplayQuery request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        return Task.FromResult(formatter.Format(request.AmountRials, request.Unit, request.PersianDigits));
    }
}

internal sealed class ListLocalizedEnumsQueryHandler : IQueryHandler<ListLocalizedEnumsQuery, LocalizedEnumCatalogDto>
{
    private static readonly Dictionary<string, Type> Catalog = new(StringComparer.OrdinalIgnoreCase)
    {
        ["LiquidAccountKind"] = typeof(LiquidAccountKind),
        ["LedgerTransactionKind"] = typeof(LedgerTransactionKind),
        ["AppLockMode"] = typeof(AppLockModeApi),
    };

    private static readonly Dictionary<(Type, string), string> EnglishLabels = new()
    {
        [(typeof(LiquidAccountKind), nameof(LiquidAccountKind.Bank))] = "Bank",
        [(typeof(LiquidAccountKind), nameof(LiquidAccountKind.ForeignCurrency))] = "Foreign currency",
        [(typeof(LiquidAccountKind), nameof(LiquidAccountKind.Wallet))] = "Wallet",
        [(typeof(LiquidAccountKind), nameof(LiquidAccountKind.Cash))] = "Cash",
        [(typeof(LedgerTransactionKind), nameof(LedgerTransactionKind.Income))] = "Income",
        [(typeof(LedgerTransactionKind), nameof(LedgerTransactionKind.Expense))] = "Expense",
        [(typeof(LedgerTransactionKind), nameof(LedgerTransactionKind.Transfer))] = "Transfer",
        [(typeof(AppLockModeApi), nameof(AppLockModeApi.None))] = "None",
        [(typeof(AppLockModeApi), nameof(AppLockModeApi.Pin))] = "PIN",
        [(typeof(AppLockModeApi), nameof(AppLockModeApi.Biometric))] = "Biometric",
    };

    public Task<LocalizedEnumCatalogDto> HandleAsync(ListLocalizedEnumsQuery request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        var useEn = request.Locale is not null &&
                    request.Locale.StartsWith("en", StringComparison.OrdinalIgnoreCase);

        var types = new List<LocalizedEnumTypeDto>();
        foreach (var name in request.TypeNames.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!Catalog.TryGetValue(name, out var enumType) || !enumType.IsEnum)
                continue;

            var members = Enum.GetNames(enumType)
                .Select(member =>
                {
                    var value = Enum.Parse(enumType, member);
                    var fa = GetDescription(enumType, member) ?? member;
                    var en = EnglishLabels.TryGetValue((enumType, member), out var label) ? label : member;
                    return new LocalizedEnumMemberDto(
                        member,
                        Convert.ToInt32(value, System.Globalization.CultureInfo.InvariantCulture).ToString(System.Globalization.CultureInfo.InvariantCulture),
                        useEn ? en : fa);
                })
                .ToList();

            types.Add(new LocalizedEnumTypeDto(enumType.Name, members));
        }

        return Task.FromResult(new LocalizedEnumCatalogDto(types));
    }

    private static string? GetDescription(Type enumType, string member)
    {
        var field = enumType.GetField(member, BindingFlags.Public | BindingFlags.Static);
        return field?.GetCustomAttribute<DescriptionAttribute>()?.Description;
    }
}

internal sealed class GetClientSettingsSchemaQueryHandler : IQueryHandler<GetClientSettingsSchemaQuery, ClientSettingsSchemaDto>
{
    public Task<ClientSettingsSchemaDto> HandleAsync(GetClientSettingsSchemaQuery request, CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        var modes = new[]
        {
            new AppLockModeOptionDto(AppLockModeApi.None, "بدون قفل", "None"),
            new AppLockModeOptionDto(AppLockModeApi.Pin, "رمز", "PIN"),
            new AppLockModeOptionDto(AppLockModeApi.Biometric, "بیومتریک", "Biometric"),
        };

        return Task.FromResult(new ClientSettingsSchemaDto("1.0", modes, HideAmountsSupported: true));
    }
}